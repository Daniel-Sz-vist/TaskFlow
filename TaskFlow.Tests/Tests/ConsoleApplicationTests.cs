using TaskFlow.App;
using TaskFlow.Core.Models;
using TaskFlow.Core.Repositories;

namespace TaskFlow.Tests.Tests;

public sealed class ConsoleApplicationTests : IDisposable
{
    private readonly string _directory = Path.Combine(Path.GetTempPath(), $"TaskFlow.Console.Tests.{Guid.NewGuid():N}");
    private string DataFile => Path.Combine(_directory, "data.json");

    [Fact]
    public void Menu_CreatesProjectAndTaskDisplaysFourColumnsAndReloadsSavedData()
    {
        var repository = new TaskFlowRepository();
        var output = new StringWriter();
        var commands = new[] { "2", "Projekt testowy", "Opis", "5", "Pierwsze zadanie", "Anna", "2", "3", "4", "0" };

        Assert.Equal(0, Create(repository, commands, output).Run());

        var loaded = new JsonTaskFlowStore().Load(DataFile);
        Assert.Equal("Projekt testowy", Assert.Single(loaded.Projects).Name);
        var task = Assert.Single(loaded.Tasks);
        Assert.Equal("Pierwsze zadanie", task.Title);
        Assert.Equal("Anna", task.Assignee);
        Assert.Equal(TaskState.InProgress, task.Status);
        Assert.Equal(TaskPriority.High, task.Priority);
        var header = Assert.Single(output.ToString().Split('\n').Where(line => line.Contains("Osoba odpowiedzialna") && line.Contains("Priorytet")));
        Assert.Equal(4, header.Split('|').Length);
        Assert.DoesNotContain("Błąd:", output.ToString());
    }

    [Fact]
    public void EmptyInput_DoesNotSeedOrWriteData()
    {
        var repository = new TaskFlowRepository();
        Assert.Equal(0, Create(repository, [], new StringWriter()).Run());
        Assert.Empty(repository.Projects);
        Assert.Empty(repository.Tasks);
        Assert.False(File.Exists(DataFile));
    }

    [Fact]
    public void InvalidMenuAndMissingFields_DoNotCreatePartialRecords()
    {
        var repository = new TaskFlowRepository();
        var output = new StringWriter();
        var commands = new[] { "xyz", "4", "2", " ", "2", "Projekt", "", "5", "Tytuł", "", "0" };

        Assert.Equal(0, Create(repository, commands, output).Run());

        Assert.Single(repository.Projects);
        Assert.Empty(repository.Tasks);
        Assert.Contains("Wybierz numer z menu", output.ToString());
        Assert.Contains("Najpierw utwórz lub wybierz projekt", output.ToString());
        Assert.Contains("To pole jest wymagane", output.ToString());
    }

    [Fact]
    public void MissingWorkflow_ReportsPendingIntegrationWithoutChangingTasks()
    {
        var repository = new TaskFlowRepository();
        var project = repository.AddProject("Projekt");
        var task = repository.AddTask(project.Id, "Bez zmian", "Anna");
        var output = new StringWriter();

        Assert.Equal(0, Create(repository, ["3", "1", "6", "7", "8", "4", "0"], output).Run());

        Assert.Equal("Bez zmian", task.Title);
        Assert.Equal(TaskState.NotStarted, task.Status);
        Assert.Equal(3, output.ToString().Split("oczekują na integrację").Length - 1);
        Assert.Contains("Bez zmian", output.ToString());
    }

    [Fact]
    public void WorkflowIntegration_ForwardsVisibleRowEditFiltersAndSummary()
    {
        var repository = new TaskFlowRepository();
        var project = repository.AddProject("Projekt");
        repository.AddTask(project.Id, "Ukryte", "Anna");
        var visible = repository.AddTask(project.Id, "Widoczne", "Jan");
        var workflow = new RecordingWorkflow(visible);
        var output = new StringWriter();
        var commands = new[] { "3", "1", "7", "2", "Jan", "6", "1", "Poprawione", "", "3", "4", "8", "0" };

        Assert.Equal(0, Create(repository, commands, output, workflow).Run());

        Assert.Equal((project.Id, (TaskState?)TaskState.InProgress, "Jan"), workflow.LastFilter);
        Assert.Equal((visible.Id, project.Id, "Poprawione", "Jan", TaskState.Completed, TaskPriority.Critical), workflow.LastUpdate);
        Assert.Equal(project.Id, workflow.SummaryProjectId);
        Assert.Contains("Zakończone: 7", output.ToString());
        Assert.DoesNotContain("Błąd:", output.ToString());
    }

    private sealed class RecordingWorkflow(TaskItem visible) : ITaskWorkflow
    {
        public (Guid, TaskState?, string?) LastFilter { get; private set; }
        public (Guid, Guid, string, string, TaskState, TaskPriority) LastUpdate { get; private set; }
        public Guid SummaryProjectId { get; private set; }

        public IEnumerable<TaskItem> FilterTasks(Guid projectId, TaskState? status, string? assignee)
        {
            LastFilter = (projectId, status, assignee);
            return [visible];
        }

        public void UpdateTask(Guid taskId, Guid projectId, string title, string assignee, TaskState status, TaskPriority priority)
        {
            LastUpdate = (taskId, projectId, title, assignee, status, priority);
        }

        public IReadOnlyDictionary<TaskState, int> GetStatusSummary(Guid projectId)
        {
            SummaryProjectId = projectId;
            return new Dictionary<TaskState, int> { [TaskState.Completed] = 7 };
        }
    }

    [Fact]
    public void SaveFailure_IsReportedAndEofReturnsFailure()
    {
        Directory.CreateDirectory(DataFile);
        var output = new StringWriter();
        var repository = new TaskFlowRepository();

        Assert.Equal(1, Create(repository, ["2", "Projekt", ""], output).Run());

        Assert.Contains("Nie zapisano danych", output.ToString());
        Assert.Single(repository.Projects);
    }

    private ConsoleApplication Create(TaskFlowRepository repository, string[] commands, TextWriter output, ITaskWorkflow? workflow = null)
    {
        var text = commands.Length == 0 ? "" : string.Join(Environment.NewLine, commands) + Environment.NewLine;
        return new ConsoleApplication(repository, new JsonTaskFlowStore(), DataFile, new StringReader(text), output, workflow);
    }

    public void Dispose()
    {
        if (Directory.Exists(_directory)) Directory.Delete(_directory, recursive: true);
    }
}
