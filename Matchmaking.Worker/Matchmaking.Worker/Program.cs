using Matchmaking.Worker.Communication;
using Matchmaking.Worker.Input;
using Matchmaking.Worker.Settings;
using System.Text.Json;


const string CFG_PATH = "config.json";

CancellationTokenSource cts = new CancellationTokenSource();
string cfgString = await File.ReadAllTextAsync(CFG_PATH);
AppSettings? appSettings = JsonSerializer.Deserialize<AppSettings>(cfgString);
if (appSettings == null)
{
    Console.WriteLine("Config file is missing or in wrong format. Application will be closed now");
    Console.ReadKey(false);
    return;
}

KafkaHost kafkaHost = new KafkaHost(appSettings.KafkaSettings);
WorkerHost workerHost = new WorkerHost(appSettings, kafkaHost.Producer);
KafkaConsumerHost kafkaConsumerHost = new KafkaConsumerHost(appSettings.KafkaSettings, kafkaHost, workerHost.Writer);

InputProcessor reader = new InputProcessor(cts, workerHost, kafkaConsumerHost);

Console.WriteLine("Type something (type 'exit' to quit):");

Task consumerTask = kafkaConsumerHost.StartAsync(cts.Token);
Task readTask = reader.StartReadingAsync();
Task workerTask = workerHost.StartAsync(cts.Token);

await Task.WhenAny(workerTask, readTask, consumerTask);