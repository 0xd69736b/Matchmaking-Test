using Matchmaking.Service.Data;
using Matchmaking.Service.Storage;
using System;
using System.IO;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;


namespace Matchmaking.Service.Endpoints
{
    internal class RetrieveMatchInformation : IEndpoint
    {
        private readonly IStorage storage;

        public string Path { get { return "/match/info"; } }

        public string Method { get { return "POST"; } }

        public RetrieveMatchInformation(IStorage storage) 
        {
            this.storage = storage;
        }

        public async Task HandleAsync(HttpListenerContext context)
        {
            using var reader = new StreamReader(context.Request.InputStream, context.Request.ContentEncoding);
            var body = await reader.ReadToEndAsync();

            try
            {
                MatchInformationRequestData? request = JsonSerializer.Deserialize<MatchInformationRequestData>(body);

                if (request == null || string.IsNullOrWhiteSpace(request.UserId))
                {
                    context.Response.StatusCode = (int)HttpStatusCode.BadRequest;
                    await WriteResponse(context.Response, "Missing required field 'userId'.");
                    return;
                }

                MatchStorageData storageData = await storage.GetMatchByUserAsync(request.UserId);

                if (!storageData.HasRecord)
                {
                    context.Response.StatusCode = (int)HttpStatusCode.NotFound;
                    await WriteResponse(context.Response, "Match for such userId not found.");
                    return;
                }

                context.Response.StatusCode = (int)HttpStatusCode.OK;
                await WriteResponse(context.Response, "Match for such userId not found.");

                await WriteResponse(context.Response, JsonSerializer.Serialize(storageData.MatchResponseData));
            }
            catch (Exception ex)
            {
                context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                await WriteResponse(context.Response, $"Error: {ex.Message}");
            }
        }

        private static async Task WriteResponse(HttpListenerResponse response, string text)
        {
            var buffer = Encoding.UTF8.GetBytes(text);
            response.ContentLength64 = buffer.Length;
            response.ContentType = "application/json";
            await response.OutputStream.WriteAsync(buffer, 0, buffer.Length);
            response.Close();
        }

        public ValueTask DisposeAsync()
        {
            return ValueTask.CompletedTask;
        }
    }
}
