using TaskFlow.Core.Models;
using TaskFlow.Core.Repositories;

var dataFile = Path.Combine(Environment.CurrentDirectory, "taskflow.json");
var store = new JsonTaskFlowStore();

TaskFlowRepository repository;
try
{
    repository = store.Load(dataFile);
}
catch (InvalidDataException exception)
{
    Console.Error.WriteLine(exception.Message);
    return;
}

if (repository.Projects.Count == 0)
{
    var initialProject = repository.AddProject("TaskFlow MVP", "Initial project scaffolding and data model.");
    repository.AddTask(initialProject.Id, "Prepare domain model", "Daniel", TaskState.InProgress, TaskPriority.High);
    repository.AddTask(initialProject.Id, "Document repository setup", "Joanna", TaskState.NotStarted, TaskPriority.Medium);
    store.Save(dataFile, repository);
}

var project = repository.Projects[0];

Console.WriteLine($"Project: {project.Name}");
Console.WriteLine("Task | Assignee | Status | Priority");
Console.WriteLine("--------------------------------");

foreach (var task in repository.GetTasksForProject(project.Id))
{
    Console.WriteLine($"{task.Title} | {task.Assignee} | {task.Status} | {task.Priority}");
}
