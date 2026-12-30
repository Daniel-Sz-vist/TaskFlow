using TaskFlow.App;
using TaskFlow.Core.Repositories;

if (args.Length != 0 && (args.Length != 2 || args[0] != "--data"))
{
    Console.Error.WriteLine("Użycie: TaskFlow.App [--data ścieżka-do-pliku.json]");
    return 1;
}

var dataFile = args.Length == 2 ? args[1] : Path.Combine(Environment.CurrentDirectory, "taskflow.json");
var store = new JsonTaskFlowStore();
try
{
    var repository = store.Load(dataFile);
    return new ConsoleApplication(repository, store, dataFile, Console.In, Console.Out).Run();
}
catch (Exception exception) when (exception is InvalidDataException or IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException)
{
    Console.Error.WriteLine($"Błąd odczytu danych: {exception.Message}");
    return 1;
}
