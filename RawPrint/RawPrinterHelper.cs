using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace RawPrint
{
    public class RawPrinterHelper
    {
        // Structure and API declarions:
        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Ansi)]
        public class DOCINFOA
        {
            [MarshalAs(UnmanagedType.LPStr)]
            public string pDocName;
            [MarshalAs(UnmanagedType.LPStr)]
            public string pOutputFile;
            [MarshalAs(UnmanagedType.LPStr)]
            public string pDataType;
        }
        [DllImport("winspool.Drv", EntryPoint = "OpenPrinterA", SetLastError = true, CharSet = CharSet.Ansi, ExactSpelling = true, CallingConvention = CallingConvention.StdCall)]
        public static extern bool OpenPrinter([MarshalAs(UnmanagedType.LPStr)] string szPrinter, out IntPtr hPrinter, IntPtr pd);

        [DllImport("winspool.Drv", EntryPoint = "ClosePrinter", SetLastError = true, ExactSpelling = true, CallingConvention = CallingConvention.StdCall)]
        public static extern bool ClosePrinter(IntPtr hPrinter);

        [DllImport("winspool.Drv", EntryPoint = "StartDocPrinterA", SetLastError = true, CharSet = CharSet.Ansi, ExactSpelling = true, CallingConvention = CallingConvention.StdCall)]
        public static extern bool StartDocPrinter(IntPtr hPrinter, Int32 level, [In, MarshalAs(UnmanagedType.LPStruct)] DOCINFOA di);

        [DllImport("winspool.Drv", EntryPoint = "EndDocPrinter", SetLastError = true, ExactSpelling = true, CallingConvention = CallingConvention.StdCall)]
        public static extern bool EndDocPrinter(IntPtr hPrinter);

        [DllImport("winspool.Drv", EntryPoint = "StartPagePrinter", SetLastError = true, ExactSpelling = true, CallingConvention = CallingConvention.StdCall)]
        public static extern bool StartPagePrinter(IntPtr hPrinter);

        [DllImport("winspool.Drv", EntryPoint = "EndPagePrinter", SetLastError = true, ExactSpelling = true, CallingConvention = CallingConvention.StdCall)]
        public static extern bool EndPagePrinter(IntPtr hPrinter);

        [DllImport("winspool.Drv", EntryPoint = "WritePrinter", SetLastError = true, ExactSpelling = true, CallingConvention = CallingConvention.StdCall)]
        public static extern bool WritePrinter(IntPtr hPrinter, IntPtr pBytes, Int32 dwCount, out Int32 dwWritten);

        private const int PRINTER_ENUM_LOCAL = 0x00000002;
        private const int PRINTER_ENUM_CONNECTIONS = 0x00000004;
        private const int ERROR_INSUFFICIENT_BUFFER = 122;

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        private struct PRINTER_INFO_4
        {
            public IntPtr pPrinterName;
            public IntPtr pServerName;
            public int Attributes;
        }

        [DllImport("winspool.drv", EntryPoint = "EnumPrintersW", SetLastError = true, CharSet = CharSet.Unicode, ExactSpelling = true, CallingConvention = CallingConvention.StdCall)]
        private static extern bool EnumPrinters(int flags, string name, int level, IntPtr pPrinterEnum, int cbBuf, out int pcbNeeded, out int pcReturned);

        // GetPrinterNames()
        // Returns the names of the printers installed on this computer and the printer
        // connections of the account the service runs as. It asks the spooler for names only
        // (level 4), which does not contact the printers or their drivers, unlike WMI's
        // Win32_Printer. Throws Win32Exception if the spooler cannot be read.
        public static List<string> GetPrinterNames()
        {
            const int flags = PRINTER_ENUM_LOCAL | PRINTER_ENUM_CONNECTIONS;
            int needed, returned;
            int size = 0;
            IntPtr buffer = IntPtr.Zero;
            try
            {
                // The list can grow between the size query and the read, so retry a few times.
                for (int attempt = 0; attempt < 5; attempt++)
                {
                    if (EnumPrinters(flags, null, 4, buffer, size, out needed, out returned))
                    {
                        var names = new List<string>(returned);
                        int stride = Marshal.SizeOf(typeof(PRINTER_INFO_4));
                        for (int i = 0; i < returned; i++)
                        {
                            var info = (PRINTER_INFO_4)Marshal.PtrToStructure(new IntPtr(buffer.ToInt64() + (long)i * stride), typeof(PRINTER_INFO_4));
                            var name = Marshal.PtrToStringUni(info.pPrinterName);
                            if (!string.IsNullOrEmpty(name)) names.Add(name);
                        }
                        return names;
                    }

                    int error = Marshal.GetLastWin32Error();
                    if (error != ERROR_INSUFFICIENT_BUFFER) throw new System.ComponentModel.Win32Exception(error);

                    if (buffer != IntPtr.Zero) Marshal.FreeHGlobal(buffer);
                    size = needed;
                    buffer = Marshal.AllocHGlobal(size);
                }
                throw new System.ComponentModel.Win32Exception(ERROR_INSUFFICIENT_BUFFER);
            }
            finally
            {
                if (buffer != IntPtr.Zero) Marshal.FreeHGlobal(buffer);
            }
        }

        // SendBytesToPrinter()
        // When the function is given a printer name and an unmanaged array
        // of bytes, the function sends those bytes to the print queue.
        // Returns true on success, false on failure.
        // The name a job shows in the Windows print queue when the caller gives none.
        // "RAW Print 1.3": the major and minor parts of AssemblyVersion in AssemblyInfo.cs.
        public static readonly string DefaultDocumentName = "RAW Print " +
            System.Reflection.Assembly.GetExecutingAssembly().GetName().Version.ToString(2);

        public static bool SendBytesToPrinter(string szPrinterName, IntPtr pBytes, Int32 dwCount)
        {
            int win32Error;
            return SendBytesToPrinter(szPrinterName, pBytes, dwCount, DefaultDocumentName, out win32Error);
        }

        // As above; on failure win32Error is the Windows error code of the step that failed
        // (0 if Windows gave none). It is read right after that step, because the cleanup
        // calls that follow can overwrite the last error.
        public static bool SendBytesToPrinter(string szPrinterName, IntPtr pBytes, Int32 dwCount, string documentName, out int win32Error)
        {
            Int32 dwWritten = 0;
            IntPtr hPrinter = new IntPtr(0);
            DOCINFOA di = new DOCINFOA();
            bool bSuccess = false; // Assume failure unless you specifically succeed.
            win32Error = 0;
            di.pDocName = string.IsNullOrEmpty(documentName) ? DefaultDocumentName : documentName;
            di.pDataType = "RAW";

            // Open the printer.
            if (OpenPrinter(szPrinterName.Normalize(), out hPrinter, IntPtr.Zero))
            {
                // Start a document.
                if (StartDocPrinter(hPrinter, 1, di))
                {
                    // Start a page.
                    if (StartPagePrinter(hPrinter))
                    {
                        // Write your bytes.
                        bSuccess = WritePrinter(hPrinter, pBytes, dwCount, out dwWritten);
                        if (!bSuccess) win32Error = Marshal.GetLastWin32Error();
                        else if (dwWritten != dwCount) bSuccess = false; // the spooler took only part of the job
                        EndPagePrinter(hPrinter);
                    }
                    else
                    {
                        win32Error = Marshal.GetLastWin32Error();
                    }
                    EndDocPrinter(hPrinter);
                }
                else
                {
                    win32Error = Marshal.GetLastWin32Error();
                }
                ClosePrinter(hPrinter);
            }
            else
            {
                win32Error = Marshal.GetLastWin32Error();
            }
            return bSuccess;
        }

        public static bool SendFileToPrinter(string szPrinterName, string szFileName)
        {
            // Open the file.
            FileStream fs = new FileStream(szFileName, FileMode.Open);
            // Create a BinaryReader on the file.
            BinaryReader br = new BinaryReader(fs);
            // Dim an array of bytes big enough to hold the file's contents.
            Byte[] bytes = new Byte[fs.Length];
            bool bSuccess = false;
            // Your unmanaged pointer.
            IntPtr pUnmanagedBytes = new IntPtr(0);
            int nLength;

            nLength = Convert.ToInt32(fs.Length);
            // Read the contents of the file into the array.
            bytes = br.ReadBytes(nLength);
            // Allocate some unmanaged memory for those bytes.
            pUnmanagedBytes = Marshal.AllocCoTaskMem(nLength);
            // Copy the managed byte array into the unmanaged array.
            Marshal.Copy(bytes, 0, pUnmanagedBytes, nLength);
            // Send the unmanaged bytes to the printer.
            bSuccess = SendBytesToPrinter(szPrinterName, pUnmanagedBytes, nLength);
            // Free the unmanaged memory that you allocated earlier.
            Marshal.FreeCoTaskMem(pUnmanagedBytes);
            return bSuccess;
        }

        public static bool SendStringToPrinter(string szPrinterName, string szString)
        {
            int win32Error;
            return SendStringToPrinter(szPrinterName, szString, DefaultDocumentName, out win32Error);
        }

        public static bool SendStringToPrinter(string szPrinterName, string szString, string documentName, out int win32Error)
        {
            // Assume that the printer is expecting ANSI text (the system code page, as
            // Marshal.StringToCoTaskMemAnsi used before), and send exactly the encoded bytes:
            // no trailing null, and no reading past the end on double-byte code pages.
            byte[] bytes = Encoding.Default.GetBytes(szString);
            IntPtr pBytes = Marshal.AllocCoTaskMem(Math.Max(bytes.Length, 1));
            try
            {
                Marshal.Copy(bytes, 0, pBytes, bytes.Length);
                return SendBytesToPrinter(szPrinterName, pBytes, bytes.Length, documentName, out win32Error);
            }
            finally
            {
                Marshal.FreeCoTaskMem(pBytes);
            }
        }
    }
}
