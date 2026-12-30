using TaskFlow.Core.Models;

namespace TaskFlow.App;

/// <summary>
/// Punkt integracji menu z logiką edycji, filtrowania i statystyk.
/// Implementacja powinna korzystać z tego samego repozytorium co menu.
/// Ten projekt interfejsu nie dostarcza implementacji tych reguł.
/// </summary>
public interface ITaskWorkflow
{
    void UpdateTask(Guid taskId, Guid projectId, string title, string assignee, TaskState status, TaskPriority priority);
    IEnumerable<TaskItem> FilterTasks(Guid projectId, TaskState? status, string? assignee);
    IReadOnlyDictionary<TaskState, int> GetStatusSummary(Guid projectId);
}
