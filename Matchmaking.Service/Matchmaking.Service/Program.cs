using Matchmaking.Service.Communication;
using Matchmaking.Service.Input;
using Matchmaking.Service.Settings;
using Matchmaking.Service.Storage;
using System;
using System.IO;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;



const string CFG_PATH = "config.json";

CancellationTokenSource cts = new CancellationTokenSource();
string cfgString = await File.ReadAllTextAsync(CFG_PATH);
AppSettings? appSettings = JsonSerializer.Deserialize<AppSettings>(cfgString, new JsonSerializerOptions { IncludeFields = true});
if(appSettings == null)
{
    Console.WriteLine("Config file is missing or in wrong format. Application will be closed now");
    Console.ReadKey(false);
    return;
}

using RedisHost redisHost = new RedisHost(appSettings.RedisSettings);
IStorage matchesStorage = new RedisStorage(redisHost.Db, redisHost.Prefix);

using KafkaHost kafkaHost = new KafkaHost(appSettings.KafkaSettings);
HttpServerHost serverHost = new HttpServerHost(appSettings, kafkaHost.Producer, matchesStorage);
KafkaConsumerHost kafkaConsumerHost = new KafkaConsumerHost(appSettings.KafkaSettings, kafkaHost, redisHost);

InputProcessor reader = new InputProcessor(cts, serverHost.Listener, kafkaConsumerHost);

Console.WriteLine("Type something (type 'exit' to quit):");

Task serverTask = Task.CompletedTask;
Task consumerTask = Task.CompletedTask;
Task readTask = Task.CompletedTask;

try
{
    serverTask = serverHost.StartAsync(cts.Token);
    consumerTask = kafkaConsumerHost.StartAsync(cts.Token);
    readTask = Console.IsInputRedirected ? Task.Delay(Timeout.InfiniteTimeSpan, cts.Token) : reader.StartReadingAsync();

    await Task.WhenAny(serverTask, readTask, consumerTask);
}
finally
{
    try { cts.Cancel(); } catch { }
    try { kafkaConsumerHost.Stop(); } catch { }
    try { await serverHost.DisposeAsync(); } catch { }
    try
    {
        await Task.WhenAll(
        serverTask.ContinueWith(_ => Task.CompletedTask),
        consumerTask.ContinueWith(_ => Task.CompletedTask),
        readTask.ContinueWith(_ => Task.CompletedTask)
        ); 
    }
    catch { }
}