# RawPrint

RAW Print allows sending RAW data directly to local printers through http://localhost:9100 (configurable).  This is useful for label printing applications.

RAW Print functions as a Windows Service. You can try it out [here](https://trehoffman.github.io/RawPrint).

I was inspired to write this by programs like [KwickPython](https://kwickpos.com/opensource/index.php) and [Zebra Browser Print](https://www.zebra.com/us/en/products/software/barcode-printers/link-os/browser-print.html).

## Quick Start Instructions

Get list of available printers (GET):
```
http://localhost:9100
```

Send data to printer (GET):
```
http://localhost:9100/?printer=printer1&data=rawdata
```

Send data to printer (POST):
```
endpoint: http://localhost:9100/

body:
{
  "printer": "printer1",
  "data": "rawdata"
}
```

Jobs show in the Windows print queue as "RAW Print 1.3" (the installed version). To tell jobs apart, add an optional `job` name (`&job=Order%201234` in the URL, or `"job": "Order 1234"` in the body), and the job shows as "RAW Print 1.3 - Order 1234". Names longer than 100 characters are shortened.

Since version 1.3 the body can be sent with `Content-Type: application/json`; the service answers the browser's CORS preflight (OPTIONS) request. Earlier releases do not, so for them send the body as plain text (for example `fetch(url, { method: 'POST', body: JSON.stringify(...) })` with no `Content-Type` header).

Version 1.3 needs .NET Framework 4.8, which comes with Windows 10 (version 1903 and later) and Windows 11; the installer offers to install it otherwise.

## Responses

A successful print answers `200` with the printer and data that were sent:
```
{ "printer": "printer1", "data": "rawdata" }
```

Errors answer with a JSON body and an HTTP status code:
```
{ "error": "PRINTER NOT FOUND: printer1" }
```

| Status | Meaning |
|---|---|
| 400 | The request is missing the printer or the data, or the POST body is not a JSON object |
| 404 | No printer with that name |
| 405 | A method other than GET, POST or OPTIONS |
| 500 | Windows or the printer failed to take the job, or the printer list could not be read |

Releases before 1.3 answered every error with `200`, so clients that must support them should check for an `error` field rather than the status alone.

## Configuration Instructions

1.  Go to folder of RAW Print install.  Might be:

  ```
  C:\Program Files (x86)\TreHoffman Technologies\RAW Print
  ```

2.  Edit key values in RawPrint.exe.config file:

  ```
  <?xml version="1.0" encoding="utf-8" ?>
  <configuration>
      <startup> 
          <supportedRuntime version="v4.0" sku=".NETFramework,Version=v4.8" />
      </startup>
    <appSettings>
      <add key="Base Address" value="http://127.0.0.1"/>
      <add key="Port" value="9100"/>
    </appSettings>
  </configuration>
  ```

3.  Restart RAW Print Windows Service via "Services" GUI or run the following commands in a Windows Terminal:

  ```
  net stop "RAW Print"
  net start "RAW Print"
  ```

## Upgrading

Run the new installer over an existing install, including versions before 1.3: it removes the old version, then installs the new one, so there is no need to uninstall first. Upgrading replaces RawPrint.exe.config, so if you changed the Base Address or Port, change them again afterwards and restart the service.
