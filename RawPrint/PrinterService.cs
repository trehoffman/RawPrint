using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Diagnostics;
using System.Dynamic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Sockets;
using System.ServiceProcess;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace RawPrint
{
    public partial class PrinterService : ServiceBase
    {
        public static string BASE_ADDRESS = ConfigurationManager.AppSettings["Base Address"];
        public static string PORT = ConfigurationManager.AppSettings["Port"];
        WebServer ws;

        public PrinterService()
        {
            InitializeComponent();
        }

        protected override void OnStart(string[] args)
        {
            string baseUrl = BASE_ADDRESS + ":" + PORT + "/";
            ws = new WebServer(SendResponse, baseUrl);
            ws.Run();
        }

        protected override void OnStop()
        {
            ws.Stop();
        }

        public void onDebug()
        {
            OnStart(null);
        }

        private const int ERROR_INVALID_PRINTER_NAME = 1801;

        private const string POST_BODY_EXAMPLE = "{\"printer\": \"printer1\", \"data\": \"rawdata\"}";

        private const int MAX_JOB_NAME_LENGTH = 100;

        // GET  /                              -> 200 list of printers
        // GET  /?printer=..&data=..[&job=..]  -> 200 { printer, data } once sent
        // POST / { "printer", "data"[, "job"] } -> 200 { printer, data } once sent
        // job is optional: it names the print-queue entry "RAW Print 1.3 - <job>".
        // Errors answer { "error": "..." } with 400 (bad request), 404 (no such printer),
        // 405 (method not allowed) or 500 (the printer or Windows failed).
        public static ApiResponse SendResponse(HttpListenerRequest request)
        {
            string printerName = null;
            string printData = null;
            string jobName = null;

            if (request.HttpMethod == "GET")
            {
                foreach (string key in request.QueryString.AllKeys)
                {
                    if (key == null) continue;
                    var values = request.QueryString.GetValues(key);
                    var value = values == null || values.Length == 0 ? "" : values[values.Length - 1];
                    if (key == "p" || key == "printer")
                    {
                        printerName = value;
                    }
                    else if (key == "d" || key == "data")
                    {
                        printData = value;
                    }
                    else if (key == "job")
                    {
                        jobName = value;
                    }
                }

                // No print parameters: list the printers.
                if (printerName == null && printData == null)
                {
                    return GetPrinters();
                }
            }
            else if (request.HttpMethod == "POST")
            {
                string json;
                // JSON is UTF-8; ContentEncoding would fall back to the ANSI code page without a charset.
                using (var reader = new StreamReader(request.InputStream, Encoding.UTF8))
                {
                    json = reader.ReadToEnd();
                }

                JObject body;
                try
                {
                    body = JToken.Parse(json) as JObject;
                }
                catch (JsonException)
                {
                    body = null;
                }
                if (body == null)
                {
                    return ApiResponse.Error(400, "REQUEST BODY MUST BE A JSON OBJECT, FOR EXAMPLE " + POST_BODY_EXAMPLE);
                }

                try
                {
                    printerName = (string)body["printer"];
                    printData = (string)body["data"];
                    jobName = (string)body["job"];
                }
                catch (ArgumentException)
                {
                    return ApiResponse.Error(400, "\"printer\", \"data\" AND \"job\" MUST BE STRINGS, FOR EXAMPLE " + POST_BODY_EXAMPLE);
                }
            }
            else
            {
                return ApiResponse.Error(405, "METHOD NOT ALLOWED: USE GET OR POST");
            }

            if (string.IsNullOrEmpty(printerName))
            {
                return ApiResponse.Error(400, "NO PRINTER PROVIDED");
            }
            if (string.IsNullOrEmpty(printData))
            {
                return ApiResponse.Error(400, "NO PRINT DATA PROVIDED");
            }

            int win32Error;
            if (!RawPrinterHelper.SendStringToPrinter(printerName, printData, DocumentName(jobName), out win32Error))
            {
                var reason = win32Error == 0 ? "" : ": " + new Win32Exception(win32Error).Message;
                if (win32Error == ERROR_INVALID_PRINTER_NAME)
                {
                    return ApiResponse.Error(404, "PRINTER NOT FOUND: " + printerName);
                }
                return ApiResponse.Error(500, "ERROR SENDING DATA TO PRINTER" + reason);
            }

            return ApiResponse.Ok(new { printer = printerName, data = printData });
        }

        // "RAW Print 1.3", or "RAW Print 1.3 - <job>" when the caller names the job.
        private static string DocumentName(string jobName)
        {
            if (jobName == null) return RawPrinterHelper.DefaultDocumentName;
            // One line, without control characters, of a length the queue shows in full.
            var clean = new string(jobName.Where(ch => !char.IsControl(ch)).ToArray()).Trim();
            if (clean.Length == 0) return RawPrinterHelper.DefaultDocumentName;
            if (clean.Length > MAX_JOB_NAME_LENGTH) clean = clean.Substring(0, MAX_JOB_NAME_LENGTH);
            return RawPrinterHelper.DefaultDocumentName + " - " + clean;
        }

        private static ApiResponse GetPrinters()
        {
            try
            {
                var printers = RawPrinterHelper.GetPrinterNames()
                    .Select(name => (object)new { Name = name })
                    .ToList();
                return ApiResponse.Ok(printers);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                return ApiResponse.Error(500, "ERROR LISTING PRINTERS: " + ex.Message);
            }
        }
    }
}
