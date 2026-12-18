using System;
using System.Collections.Generic;
using System.Net;
using System.Text;
using System.Threading;
using Newtonsoft.Json;

namespace RawPrint
{
    /// <summary>A JSON response: an HTTP status code and the serialized body.</summary>
    public class ApiResponse
    {
        public int StatusCode { get; private set; }
        public string Body { get; private set; }

        public ApiResponse(int statusCode, object body)
        {
            StatusCode = statusCode;
            Body = JsonConvert.SerializeObject(body);
        }

        public static ApiResponse Ok(object body)
        {
            return new ApiResponse(200, body);
        }

        /// <summary>Errors keep the { "error": "..." } shape that clients already read.</summary>
        public static ApiResponse Error(int statusCode, string message)
        {
            return new ApiResponse(statusCode, new { error = message });
        }
    }

    public class WebServer
    {
        private readonly HttpListener _listener = new HttpListener();
        private readonly Func<HttpListenerRequest, ApiResponse> _responderMethod;

        public WebServer(IReadOnlyCollection<string> prefixes, Func<HttpListenerRequest, ApiResponse> method)
        {
            if (!HttpListener.IsSupported)
            {
                throw new NotSupportedException("Needs Windows XP SP2, Server 2003 or later.");
            }

            // URI prefixes are required eg: "http://localhost:8080/test/"
            if (prefixes == null || prefixes.Count == 0)
            {
                throw new ArgumentException("URI prefixes are required");
            }

            if (method == null)
            {
                throw new ArgumentException("responder method required");
            }

            foreach (var s in prefixes)
            {
                _listener.Prefixes.Add(s);
            }

            _responderMethod = method;
            _listener.Start();
        }

        public WebServer(Func<HttpListenerRequest, ApiResponse> method, params string[] prefixes)
           : this(prefixes, method)
        {
        }

        public void Run()
        {
            ThreadPool.QueueUserWorkItem(o =>
            {
                Console.WriteLine("Webserver running...");
                try
                {
                    while (_listener.IsListening)
                    {
                        ThreadPool.QueueUserWorkItem(c => Handle(c as HttpListenerContext), _listener.GetContext());
                    }
                }
                catch (Exception)
                {
                    // the listener was stopped
                }
            });
        }

        private void Handle(HttpListenerContext ctx)
        {
            if (ctx == null)
            {
                return;
            }

            try
            {
                var response = ctx.Response;

                // Any web page may call the service, so every response allows any origin.
                response.AppendHeader("Access-Control-Allow-Origin", "*");

                if (ctx.Request.HttpMethod == "OPTIONS")
                {
                    // CORS preflight, sent before a POST with a JSON Content-Type.
                    var requestedHeaders = ctx.Request.Headers["Access-Control-Request-Headers"];
                    response.AppendHeader("Access-Control-Allow-Methods", "GET, POST, OPTIONS");
                    response.AppendHeader("Access-Control-Allow-Headers",
                        string.IsNullOrEmpty(requestedHeaders) ? "Content-Type" : requestedHeaders);
                    // Lets Chrome send requests from public sites to this local service (Private Network Access).
                    response.AppendHeader("Access-Control-Allow-Private-Network", "true");
                    response.AppendHeader("Access-Control-Max-Age", "7200");
                    response.StatusCode = 204;
                    return;
                }

                ApiResponse result;
                try
                {
                    result = _responderMethod(ctx.Request);
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine(ex.ToString());
                    result = ApiResponse.Error(500, "INTERNAL ERROR: " + ex.Message);
                }

                var buf = Encoding.UTF8.GetBytes(result.Body);
                response.StatusCode = result.StatusCode;
                response.ContentType = "application/json; charset=utf-8";
                response.ContentLength64 = buf.Length;
                response.OutputStream.Write(buf, 0, buf.Length);
            }
            catch (Exception ex)
            {
                // the client went away before the response was written
                System.Diagnostics.Debug.WriteLine(ex.ToString());
            }
            finally
            {
                try
                {
                    ctx.Response.Close();
                }
                catch (Exception)
                {
                    // already closed
                }
            }
        }

        public void Stop()
        {
            _listener.Stop();
            _listener.Close();
        }
    }
}
