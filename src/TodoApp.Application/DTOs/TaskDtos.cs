using System.ComponentModel.DataAnnotations;
using TodoApp.Domain.Enums;

namespace TodoApp.Application.DTOs;

public record CreateTaskRequest(
    [Required(ErrorMessage = "O título é obrigatório.")]
    [MaxLength(200, ErrorMessage = "O título deve ter no máximo 200 caracteres.")]
    string Title,

    [MaxLength(2000, ErrorMessage = "A descrição deve ter no máximo 2000 caracteres.")]
    string? Description,

    TodoPriority Priority = TodoPriority.Medium,
    DateTime? DueDate = null
);

public record UpdateTaskRequest(
    [Required(ErrorMessage = "O título é obrigatório.")]
    [MaxLength(200, ErrorMessage = "O título deve ter no máximo 200 caracteres.")]
    string Title,

    [MaxLength(2000, ErrorMessage = "A descrição deve ter no máximo 2000 caracteres.")]
    string? Description,

    TodoPriority Priority,
    DateTime? DueDate
);

public record ChangeStatusRequest(TodoStatus Status);

public record TaskResponse(
    Guid Id,
    string Title,
    string? Description,
    TodoStatus Status,
    TodoPriority Priority,
    DateTime? DueDate,
    DateTime CreatedAt,
    DateTime? UpdatedAt,
    DateTime? CompletedAt,
    bool IsOverdue
);

public record PagedResult<T>(
    IReadOnlyList<T> Items,
    int Page,
    int PageSize,
    int TotalCount,
    int TotalPages
);

public record TaskQueryParams
{
    public TodoStatus? Status { get; init; }
    public TodoPriority? Priority { get; init; }
    public string? Search { get; init; }
    public string SortBy { get; init; } = "createdAt";
    public bool Desc { get; init; } = true;
    public int Page { get; init; } = 1;
    public int PageSize { get; init; } = 20;
}
