using Matchmaking.Service.Communication;
using Matchmaking.Service.Storage;
using Matchmaking.Worker.Communication;
using Matchmaking.Worker.Input;
using Matchmaking.Worker.Settings;
using Matchmaking.Worker.Storage;
using System.Text.Json;


const string CFG_PATH = "config.json";

CancellationTokenSource cts = new CancellationTokenSource();
string cfgString = await File.ReadAllTextAsync(CFG_PATH);
AppSettings? appSettings = JsonSerializer.Deserialize<AppSettings>(cfgString, new JsonSerializerOptions { IncludeFields = true});
if (appSettings == null)
{
    Console.WriteLine("Config file is missing or in wrong format. Application will be closed now");
    Console.ReadKey(false);
    return;
}

using RedisHost redisHost = new RedisHost(appSettings.RedisSettings);
IStorage storage = new RedisStorage(redisHost);
using KafkaHost kafkaHost = new KafkaHost(appSettings.KafkaSettings);
WorkerHost workerHost = new WorkerHost(appSettings, kafkaHost.Producer, storage);
KafkaConsumerHost kafkaConsumerHost = new KafkaConsumerHost(appSettings.KafkaSettings, kafkaHost, workerHost.Worker);

InputProcessor reader = new InputProcessor(cts, workerHost, kafkaConsumerHost);

Console.WriteLine("Type something (type 'exit' to quit):");

Task consumerTask = kafkaConsumerHost.StartAsync(cts.Token);

Task readTask = Console.IsInputRedirected ? Task.Delay(Timeout.InfiniteTimeSpan, cts.Token) : reader.StartReadingAsync();

Task workerTask = workerHost.StartAsync(cts.Token);

try
{
    await Task.WhenAny(workerTask, readTask, consumerTask);
}
finally
{
    cts.Cancel();
    kafkaConsumerHost.Stop();
    workerHost.Stop();
    await workerTask;
    await consumerTask;
}