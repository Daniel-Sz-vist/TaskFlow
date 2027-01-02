using TaskFlow.Core.Models;

namespace TaskFlow.Core.Repositories;

public sealed class TaskFlowRepository
{
    public List<Project> Projects { get; } = new();
    public List<TaskItem> Tasks { get; } = new();

    public Project AddProject(string name, string? description = null)
    {
        var project = new Project
        {
            Name = name,
            Description = description
        };

        project.Validate();
        Projects.Add(project);

        return project;
    }

    public TaskItem AddTask(TaskItem task)
    {
        if (task is null)
        {
            throw new ArgumentNullException(nameof(task));
        }

        task.Validate();

        if (!Projects.Any(project => project.Id == task.ProjectId))
        {
            throw new InvalidOperationException("Task cannot be added to a project that does not exist.");
        }

        Tasks.Add(task);
        return task;
    }

    public TaskItem AddTask(Guid projectId, string title, string assignee, TaskState status = TaskState.NotStarted, TaskPriority priority = TaskPriority.Medium)
    {
        var task = new TaskItem
        {
            ProjectId = projectId,
            Title = title,
            Assignee = assignee,
            Status = status,
            Priority = priority
        };

        return AddTask(task);
    }
    public void UpdateTask(Guid taskId, Guid projectId, string title, string assignee, TaskState status, TaskPriority priority)
    {
        if (taskId == Guid.Empty)
        {
            throw new ArgumentException("Task ID cannot be empty.", nameof(taskId));
        }
        var task = Tasks.FirstOrDefault(task => task.Id == taskId);

        if (task is null)
        {
            throw new InvalidOperationException("Task does not exist.");
        }

        if (!Projects.Any(project => project.Id == projectId))
        {
             throw new InvalidOperationException("Project does not exist.");
        }

        var updatedTask = new TaskItem
        {
             Id = task.Id,
            ProjectId = projectId,
            Title = title,
            Assignee = assignee,
            Status = status,
            Priority = priority,
            CreatedAt = task.CreatedAt
        };

        updatedTask.Validate();

        task.ProjectId = updatedTask.ProjectId;
        task.Title = updatedTask.Title;
        task.Assignee = updatedTask.Assignee;
        task.Status = updatedTask.Status;
        task.Priority = updatedTask.Priority;
    }



    public IEnumerable<TaskItem> GetTasksForProject(Guid projectId)
    {
        return Tasks.Where(task => task.ProjectId == projectId);
    }

    public IEnumerable<TaskItem> GetTasksByStatus(TaskState status)
    {
        return Tasks.Where(task => task.Status == status);
    }

    public IEnumerable<TaskItem> GetTasksByAssignee(string assignee)
    {
        return Tasks.Where(task => string.Equals(task.Assignee, assignee, StringComparison.OrdinalIgnoreCase));
    }
    public IEnumerable<TaskItem> FilterTasks(
    Guid projectId,
    TaskState? status,
    string? assignee)
{
    var filteredTasks = Tasks.Where(task => task.ProjectId == projectId);

    if (status.HasValue)
    {
        filteredTasks = filteredTasks.Where(task => task.Status == status.Value);
    }

    if (!string.IsNullOrWhiteSpace(assignee))
    {
        filteredTasks = filteredTasks.Where(task =>
            string.Equals(
                task.Assignee,
                assignee,
                StringComparison.OrdinalIgnoreCase));
    }

    return filteredTasks;
}
public IReadOnlyDictionary<TaskState, int> GetStatusSummary(Guid projectId)
{
    var projectTasks = Tasks.Where(task => task.ProjectId == projectId);

    return Enum.GetValues<TaskState>()
        .ToDictionary(
            status => status,
            status => projectTasks.Count(task => task.Status == status));
}
}
