using Confluent.Kafka;
using Matchmaking.Service.Data;
using Matchmaking.Service.Endpoints.MatchRequest;
using Matchmaking.Service.Settings;
using System;
using System.IO;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace Matchmaking.Service.Endpoints
{
    internal class MatchSearchRequest : IEndpoint
    {
        public string Path { get { return "/match/lookup"; } }

        public string Method { get { return "POST"; } }

        private readonly IProducer<Null, string> producer;
        private readonly IMatchRequestPublisher publisher;
        private readonly string kafkaTopic;

        public MatchSearchRequest(string kafkaTopic, int publishPeriodMs, IProducer<Null, string> producer)
        {
            this.producer = producer;
            this.kafkaTopic = kafkaTopic;

            publisher = new ThrottledMatchRequestQueue(producer, kafkaTopic, TimeSpan.FromMilliseconds(publishPeriodMs));
        }


        public async Task HandleAsync(HttpListenerContext context)
        {
            using var reader = new StreamReader(context.Request.InputStream, context.Request.ContentEncoding);
            var body = await reader.ReadToEndAsync();

            try
            {
                JsonSerializerOptions jsonOpts = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                MatchSearchRequestData? request = JsonSerializer.Deserialize<MatchSearchRequestData>(body, jsonOpts);

                if (request == null || string.IsNullOrWhiteSpace(request.Query) || string.IsNullOrWhiteSpace(request.UserId))
                {
                    await WriteResponse(context.Response, (int)HttpStatusCode.BadRequest, "Invalid request payload");
                    return;
                }
                await publisher.PublishAsync(request, CancellationToken.None);

                MatchSearchResponseData responseData = new MatchSearchResponseData
                (
                    Status: "accepted",
                    Topic: kafkaTopic,
                    Message: request
                );

                await WriteResponse(context.Response, (int)HttpStatusCode.OK, JsonSerializer.Serialize(responseData));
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

        public async ValueTask DisposeAsync()
        {
            await publisher.DisposeAsync();
        }
    }
}
