using TaskFlow.Core.Models;
using TaskFlow.Core.Repositories;

namespace TaskFlow.Tests.Tests;

public sealed class JsonTaskFlowStoreTests : IDisposable
{
    private readonly string _directory = Path.Combine(Path.GetTempPath(), $"TaskFlow.Tests.{Guid.NewGuid():N}");

    public JsonTaskFlowStoreTests()
    {
        Directory.CreateDirectory(_directory);
    }

    [Fact]
    public void SaveAndLoad_RoundTrip_PreservesProjectsAndTasks()
    {
        var filePath = Path.Combine(_directory, "round-trip.json");
        var repository = new TaskFlowRepository();
        var project = repository.AddProject("TaskFlow", "Test project");
        repository.AddTask(project.Id, "Implement JSON", "Daniel", TaskState.InProgress, TaskPriority.High);
        var store = new JsonTaskFlowStore();

        store.Save(filePath, repository);
        var loaded = store.Load(filePath);

        Assert.Single(loaded.Projects);
        Assert.Single(loaded.Tasks);
        Assert.Equal(project.Id, loaded.Projects[0].Id);
        Assert.Equal("Implement JSON", loaded.Tasks[0].Title);
        Assert.Equal(TaskState.InProgress, loaded.Tasks[0].Status);
        Assert.Equal(TaskPriority.High, loaded.Tasks[0].Priority);
    }

    [Fact]
    public void Load_MissingFile_ReturnsEmptyRepository()
    {
        var store = new JsonTaskFlowStore();

        var repository = store.Load(Path.Combine(_directory, "missing.json"));

        Assert.Empty(repository.Projects);
        Assert.Empty(repository.Tasks);
    }

    [Fact]
    public void Load_EmptyFile_ReturnsEmptyRepository()
    {
        var filePath = Path.Combine(_directory, "empty.json");
        File.WriteAllText(filePath, " ");
        var store = new JsonTaskFlowStore();

        var repository = store.Load(filePath);

        Assert.Empty(repository.Projects);
        Assert.Empty(repository.Tasks);
    }

    [Fact]
    public void Load_InvalidJson_ThrowsReadableErrorAndDoesNotOverwriteFile()
    {
        var filePath = Path.Combine(_directory, "invalid.json");
        var invalidJson = "{ definitely not json";
        File.WriteAllText(filePath, invalidJson);
        var store = new JsonTaskFlowStore();

        var exception = Assert.Throws<InvalidDataException>(() => store.Load(filePath));

        Assert.Contains("Nie można odczytać", exception.Message);
        Assert.Equal(invalidJson, File.ReadAllText(filePath));
    }

    public void Dispose()
    {
        if (Directory.Exists(_directory))
        {
            Directory.Delete(_directory, recursive: true);
        }
    }
}
