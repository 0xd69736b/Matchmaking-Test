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
                JsonSerializerOptions jsonOpts = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                MatchInformationRequestData? request = JsonSerializer.Deserialize<MatchInformationRequestData>(body, jsonOpts);

                if (request == null || string.IsNullOrWhiteSpace(request.UserId))
                {
                    await WriteResponse(context.Response, (int)HttpStatusCode.BadRequest, "Missing required field 'userId'.");
                    return;
                }

                MatchStorageData storageData = await storage.GetMatchByUserAsync(request.UserId);

                if (!storageData.HasRecord)
                {
                    await WriteResponse(context.Response, (int)HttpStatusCode.NotFound, "Match for such userId not found.");
                    return;
                }

                await WriteResponse(context.Response, (int)HttpStatusCode.OK, JsonSerializer.Serialize(storageData.MatchResponseData));
            }
            catch (Exception ex)
            {
                await WriteResponse(context.Response, (int)HttpStatusCode.InternalServerError, $"Error: {ex.Message}");
            }
        }

        private static async Task WriteResponse(HttpListenerResponse response, int statusCode, string text)
        {
            var buffer = Encoding.UTF8.GetBytes(text);
            response.StatusCode = statusCode;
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
