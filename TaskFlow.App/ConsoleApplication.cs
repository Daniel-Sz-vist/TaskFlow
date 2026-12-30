using TaskFlow.Core.Models;
using TaskFlow.Core.Repositories;

namespace TaskFlow.App;

public sealed class ConsoleApplication(
    TaskFlowRepository repository, JsonTaskFlowStore store, string dataFile, TextReader input, TextWriter output, ITaskWorkflow? workflow = null)
{
    private Guid? _projectId;
    private TaskState? _status;
    private string? _assignee;
    private bool _hasUnsavedChanges;

    public int Run()
    {
        output.WriteLine("TaskFlow 0.1 | Zarządzanie projektami i zadaniami");
        while (true)
        {
            output.WriteLine();
            var project = repository.Projects.FirstOrDefault(item => item.Id == _projectId);
            output.WriteLine($"Projekt: {project?.Name ?? "nie wybrano"}");
            output.WriteLine("1. Projekty  2. Nowy projekt  3. Wybierz projekt  4. Zadania");
            output.WriteLine("5. Nowe zadanie  6. Edytuj zadanie  7. Filtry  8. Podsumowanie  9. Zapisz  0. Zakończ");
            try
            {
                switch (Read("Wybór: "))
                {
                    case "1": ShowProjects(); break;
                    case "2": AddProject(); break;
                    case "3": SelectProject(); break;
                    case "4": ShowTasks(); break;
                    case "5": AddTask(); break;
                    case "6": EditTask(); break;
                    case "7": SetFilters(); break;
                    case "8": ShowSummary(); break;
                    case "9": Save(); break;
                    case "0": if (Save()) return 0; break;
                    default: output.WriteLine("Wybierz numer z menu."); break;
                }
            }
            catch (EndOfStreamException)
            {
                return Save() ? 0 : 1;
            }
            catch (Exception exception) when (exception is ArgumentException or InvalidOperationException)
            {
                output.WriteLine($"Błąd: {exception.Message}");
            }
        }
    }

    private void ShowProjects()
    {
        if (repository.Projects.Count == 0) output.WriteLine("Brak projektów. Wybierz 2, aby utworzyć projekt.");
        for (var index = 0; index < repository.Projects.Count; index++)
        {
            var project = repository.Projects[index];
            output.WriteLine($"{index + 1}. {Cell(project.Name, 60)} | {Cell(project.Description ?? "", 80)}");
        }
    }

    private void AddProject()
    {
        var name = Required("Nazwa projektu: ");
        var description = Read("Opis (opcjonalny): ");
        _projectId = repository.AddProject(name, description).Id;
        ResetFilters();
        Changed("Utworzono i wybrano projekt.");
    }

    private void SelectProject()
    {
        ShowProjects();
        if (repository.Projects.Count == 0) return;
        _projectId = repository.Projects[SelectIndex("Numer projektu: ", repository.Projects.Count)].Id;
        ResetFilters();
    }

    private Guid RequireProject() => _projectId ?? throw new InvalidOperationException("Najpierw utwórz lub wybierz projekt (2 lub 3).");

    private List<TaskItem> ShowTasks()
    {
        var projectId = RequireProject();
        var tasks = (_status.HasValue || _assignee is not null
            ? RequireWorkflow().FilterTasks(projectId, _status, _assignee)
            : repository.GetTasksForProject(projectId)).ToList();
        output.WriteLine($"Filtry: status = {(_status.HasValue ? StatusName(_status.Value) : "wszystkie")}, osoba = {_assignee ?? "wszystkie"}");
        output.WriteLine($"{"Zadanie",-42} | {"Osoba odpowiedzialna",-24} | {"Status",-16} | Priorytet");
        output.WriteLine(new string('=', 105));
        for (var index = 0; index < tasks.Count; index++)
        {
            var task = tasks[index];
            output.WriteLine($"{Cell($"{index + 1}. {task.Title}", 42),-42} | {Cell(task.Assignee, 24),-24} | {StatusName(task.Status),-16} | {PriorityName(task.Priority)}");
        }
        if (tasks.Count == 0) output.WriteLine("Brak zadań spełniających filtry.");
        return tasks;
    }

    private void AddTask()
    {
        var projectId = RequireProject();
        var title = Required("Tytuł: ");
        var assignee = Required("Osoba odpowiedzialna: ");
        var status = SelectEnum(TaskState.NotStarted, StatusName);
        var priority = SelectEnum(TaskPriority.Medium, PriorityName);
        repository.AddTask(projectId, title, assignee, status, priority);
        Changed("Dodano zadanie. Aktywne filtry mogą je ukryć.");
    }

    private void EditTask()
    {
        RequireProject();
        var taskWorkflow = RequireWorkflow();
        var tasks = ShowTasks();
        if (tasks.Count == 0) return;
        var task = tasks[SelectIndex("Numer zadania z widocznej tabeli: ", tasks.Count)];
        output.WriteLine("Enter zachowuje dotychczasową wartość.");
        var title = Read($"Tytuł [{Cell(task.Title, 60)}]: ");
        var assignee = Read($"Osoba [{Cell(task.Assignee, 60)}]: ");
        var status = SelectEnum(task.Status, StatusName);
        var priority = SelectEnum(task.Priority, PriorityName);
        taskWorkflow.UpdateTask(task.Id, task.ProjectId, title.Length == 0 ? task.Title : title,
            assignee.Length == 0 ? task.Assignee : assignee, status, priority);
        Changed("Zmieniono zadanie.");
    }

    private void SetFilters()
    {
        RequireProject();
        RequireWorkflow();
        output.WriteLine("Status: Enter = wszystkie");
        var values = Enum.GetValues<TaskState>();
        for (var index = 0; index < values.Length; index++) output.WriteLine($"{index + 1}. {StatusName(values[index])}");
        var status = Read("Numer statusu: ");
        TaskState? selected = status.Length == 0 ? null : values[ParseIndex(status, values.Length)];
        var assignee = Read("Osoba (Enter = wszystkie): ");
        _status = selected;
        _assignee = assignee.Length == 0 ? null : assignee;
        ShowTasks();
    }

    private ITaskWorkflow RequireWorkflow() => workflow
        ?? throw new InvalidOperationException("Edycja, filtry i podsumowania oczekują na integrację logiki aplikacji.");

    private void ResetFilters()
    {
        _status = null;
        _assignee = null;
    }

    private void ShowSummary()
    {
        var projectId = RequireProject();
        var counts = RequireWorkflow().GetStatusSummary(projectId);
        output.WriteLine("Podsumowanie całego wybranego projektu (bez filtrów):");
        foreach (var pair in counts) output.WriteLine($"{StatusName(pair.Key)}: {pair.Value}");
        output.WriteLine($"Razem: {counts.Values.Sum()}");
    }

    private T SelectEnum<T>(T current, Func<T, string> label) where T : struct, Enum
    {
        var values = Enum.GetValues<T>();
        for (var index = 0; index < values.Length; index++) output.WriteLine($"{index + 1}. {label(values[index])}");
        var value = Read($"Numer (Enter = {label(current)}): ");
        return value.Length == 0 ? current : values[ParseIndex(value, values.Length)];
    }

    private int SelectIndex(string prompt, int count) => ParseIndex(Read(prompt), count);

    private static int ParseIndex(string value, int count)
    {
        if (!int.TryParse(value, out var number) || number < 1 || number > count)
            throw new ArgumentException($"Wpisz numer od 1 do {count}.");
        return number - 1;
    }

    private string Required(string prompt)
    {
        var value = Read(prompt);
        if (value.Length == 0) throw new ArgumentException("To pole jest wymagane.");
        return value;
    }

    private string Read(string prompt)
    {
        output.Write(prompt);
        return (input.ReadLine() ?? throw new EndOfStreamException()).Trim();
    }

    private void Changed(string message)
    {
        _hasUnsavedChanges = true;
        output.WriteLine(message);
        Save();
    }

    private bool Save()
    {
        if (!_hasUnsavedChanges) return true;
        try
        {
            store.Save(dataFile, repository);
            _hasUnsavedChanges = false;
            output.WriteLine("Zapisano dane.");
            return true;
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or ArgumentException or InvalidOperationException or NotSupportedException)
        {
            output.WriteLine($"Nie zapisano danych: {exception.Message}");
            output.WriteLine("Zmiany pozostają w pamięci. Usuń przyczynę błędu i wybierz 9, aby ponowić zapis.");
            return false;
        }
    }

    private static string Cell(string value, int width)
    {
        var text = new string(value.Select(character => char.IsControl(character) ? ' ' : character).ToArray());
        return text.Length <= width ? text : text[..(width - 1)] + "…";
    }

    private static string StatusName(TaskState status) => status switch
    {
        TaskState.NotStarted => "Nierozpoczęte",
        TaskState.InProgress => "W toku",
        TaskState.Completed => "Zakończone",
        TaskState.Blocked => "Zablokowane",
        _ => throw new ArgumentException("Niepoprawny status.")
    };

    private static string PriorityName(TaskPriority priority) => priority switch
    {
        TaskPriority.Low => "Niski",
        TaskPriority.Medium => "Średni",
        TaskPriority.High => "Wysoki",
        TaskPriority.Critical => "Krytyczny",
        _ => throw new ArgumentException("Niepoprawny priorytet.")
    };
}
