using TodoApp.Domain.Enums;

namespace TodoApp.Domain.Entities;

public class TodoTask
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public string Title { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public TodoStatus Status { get; private set; } = TodoStatus.Pending;
    public TodoPriority Priority { get; private set; } = TodoPriority.Medium;
    public DateTime? DueDate { get; private set; }
    public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; private set; }
    public DateTime? CompletedAt { get; private set; }

    // EF Core precisa de um construtor sem parâmetros
    private TodoTask() { }

    public TodoTask(string title, string? description, TodoPriority priority, DateTime? dueDate)
    {
        SetTitle(title);
        Description = description;
        Priority = priority;
        DueDate = dueDate;
    }

    public void SetTitle(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("O título da tarefa é obrigatório.", nameof(title));
        if (title.Length > 200)
            throw new ArgumentException("O título deve ter no máximo 200 caracteres.", nameof(title));

        Title = title.Trim();
        Touch();
    }

    public void Update(string title, string? description, TodoPriority priority, DateTime? dueDate)
    {
        SetTitle(title);
        Description = description;
        Priority = priority;
        DueDate = dueDate;
        Touch();
    }

    public void ChangeStatus(TodoStatus newStatus)
    {
        if (Status == newStatus) return;

        Status = newStatus;
        CompletedAt = newStatus == TodoStatus.Done ? DateTime.UtcNow : null;
        Touch();
    }

    private void Touch() => UpdatedAt = DateTime.UtcNow;
}
