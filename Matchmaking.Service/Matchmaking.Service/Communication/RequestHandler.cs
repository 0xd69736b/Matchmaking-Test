using Matchmaking.Service.Endpoints;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Matchmaking.Service.Communication
{
    internal class RequestHandler
    {
        private readonly Dictionary<string, IEndpoint> endpoints = new Dictionary<string, IEndpoint>();


        public void RegisterEndpoint(IEndpoint endpoint)
        {
            endpoints.Add(endpoint.Path, endpoint);
        }

        public async Task HandleAsync(HttpListenerContext context)
        {
            try
            {
                bool hasEndpoint = endpoints.TryGetValue(context.Request.Url!.AbsolutePath, out IEndpoint? endpoint);

                if (!hasEndpoint || !(endpoint!.Method.Equals(context.Request.HttpMethod, System.StringComparison.OrdinalIgnoreCase)))
                {
                    await WriteJson(context.Response, (int)HttpStatusCode.NotFound, "Not Found");
                    return;
                }

                await endpoint.HandleAsync(context);
            }
            catch (Exception ex)
            {
                await WriteJson(context.Response, (int)HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        public async ValueTask DisposeAsync()
        {
            foreach(KeyValuePair<string, IEndpoint> kvp in endpoints)
            {
                await kvp.Value.DisposeAsync();
            }
            endpoints.Clear();
        }

        private async Task WriteJson(HttpListenerResponse res, int status, string text)
        {
            var bytes = Encoding.UTF8.GetBytes(text);
            res.StatusCode = status;
            res.ContentType = "application/json";
            res.ContentLength64 = bytes.Length;
            await res.OutputStream.WriteAsync(bytes, 0, bytes.Length);
            res.OutputStream.Close();
        }
    }
}
