using System.Text.Json;
using System.Text.Json.Serialization;
using TaskFlow.Core.Models;

namespace TaskFlow.Core.Repositories;

public sealed class JsonTaskFlowStore
{
    private readonly JsonSerializerOptions _options = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = true
    };

    public JsonTaskFlowStore()
    {
        _options.Converters.Add(new JsonStringEnumConverter());
    }

    public TaskFlowRepository Load(string filePath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);

        if (!File.Exists(filePath))
        {
            return new TaskFlowRepository();
        }

        var json = File.ReadAllText(filePath);
        if (string.IsNullOrWhiteSpace(json))
        {
            return new TaskFlowRepository();
        }

        TaskFlowData? data;
        try
        {
            data = JsonSerializer.Deserialize<TaskFlowData>(json, _options);
        }
        catch (JsonException exception)
        {
            throw new InvalidDataException($"Nie można odczytać pliku danych '{filePath}'. Niepoprawny JSON: {exception.Message}", exception);
        }

        if (data is null)
        {
            throw new InvalidDataException($"Nie można odczytać pliku danych '{filePath}'. Oczekiwano obiektu JSON.");
        }

        if (data.Projects is null || data.Tasks is null)
        {
            throw new InvalidDataException($"Nie można odczytać pliku danych '{filePath}'. Obiekt musi zawierać pola \"projects\" i \"tasks\".");
        }

        var repository = new TaskFlowRepository();
        try
        {
            foreach (var project in data.Projects)
            {
                project.Validate();
                repository.Projects.Add(project);
            }

            var projectIds = repository.Projects.Select(project => project.Id).ToHashSet();
            foreach (var task in data.Tasks)
            {
                task.Validate();
                if (!projectIds.Contains(task.ProjectId))
                {
                    throw new InvalidOperationException($"Zadanie '{task.Title}' odwołuje się do nieistniejącego projektu.");
                }

                repository.Tasks.Add(task);
            }
        }
        catch (Exception exception) when (exception is ArgumentException or InvalidOperationException)
        {
            throw new InvalidDataException($"Nie można odczytać pliku danych '{filePath}'. Niepoprawne dane: {exception.Message}", exception);
        }

        return repository;
    }

    public void Save(string filePath, TaskFlowRepository repository)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);
        ArgumentNullException.ThrowIfNull(repository);

        foreach (var project in repository.Projects)
        {
            project.Validate();
        }

        var projectIds = repository.Projects.Select(project => project.Id).ToHashSet();
        foreach (var task in repository.Tasks)
        {
            task.Validate();
            if (!projectIds.Contains(task.ProjectId))
            {
                throw new InvalidOperationException($"Zadanie '{task.Title}' odwołuje się do nieistniejącego projektu.");
            }
        }

        var fullPath = Path.GetFullPath(filePath);
        var directory = Path.GetDirectoryName(fullPath);
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        var data = new TaskFlowData
        {
            Projects = repository.Projects,
            Tasks = repository.Tasks
        };

        var temporaryPath = Path.Combine(directory ?? Environment.CurrentDirectory, $".{Path.GetFileName(fullPath)}.{Guid.NewGuid():N}.tmp");
        try
        {
            File.WriteAllText(temporaryPath, JsonSerializer.Serialize(data, _options));
            File.Move(temporaryPath, fullPath, overwrite: true);
        }
        finally
        {
            if (File.Exists(temporaryPath))
            {
                File.Delete(temporaryPath);
            }
        }
    }

    private sealed class TaskFlowData
    {
        [JsonRequired]
        public List<Project>? Projects { get; set; }

        [JsonRequired]
        public List<TaskItem>? Tasks { get; set; }
    }
}
