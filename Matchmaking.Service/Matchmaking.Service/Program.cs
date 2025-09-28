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
AppSettings appSettings = JsonSerializer.Deserialize<AppSettings>(cfgString);
if(appSettings == null)
{
    Console.WriteLine("Config file is missing or in wrong format. Application will be closed now");
    Console.ReadKey(false);
    return;
}

RedisHost redisHost = new RedisHost(appSettings.RedisSettings);
IStorage matchesStorage = new RedisStorage(redisHost.Db, redisHost.Prefix);

KafkaHost kafkaHost = new KafkaHost(appSettings.KafkaSettings);
HttpServerHost serverHost = new HttpServerHost(appSettings, kafkaHost.Producer, matchesStorage);
KafkaConsumerHost kafkaConsumerHost = new KafkaConsumerHost(appSettings.KafkaConsumerSettings, kafkaHost, redisHost);

InputProcessor reader = new InputProcessor(cts, serverHost.Listener, kafkaConsumerHost);

Console.WriteLine("Type something (type 'exit' to quit):");

Task serverTask = serverHost.StartAsync(cts.Token);
Task consumerTask = kafkaConsumerHost.StartAsync(cts.Token);
Task readTask = reader.StartReadingAsync();

await Task.WhenAny(serverTask, readTask, consumerTask);