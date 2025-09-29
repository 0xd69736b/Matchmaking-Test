using Matchmaking.Service.Endpoints;
using System.Collections.Generic;
using System.IO;
using System.Net;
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
            bool hasEndpoint = endpoints.TryGetValue(context.Request.Url!.AbsolutePath, out IEndpoint? endpoint);

            if(!hasEndpoint || !(endpoint!.Method.Equals(context.Request.HttpMethod)))
            {
                context.Response.StatusCode = (int)HttpStatusCode.NotFound;
                using var writer = new StreamWriter(context.Response.OutputStream);
                await writer.WriteAsync("Not Found");
                context.Response.Close();
                return;
            }

            await endpoint.HandleAsync(context);
        }

        public async ValueTask DisposeAsync()
        {
            foreach(KeyValuePair<string, IEndpoint> kvp in endpoints)
            {
                await kvp.Value.DisposeAsync();
            }
            endpoints.Clear();
        }
    }
}
