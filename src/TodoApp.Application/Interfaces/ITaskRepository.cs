using TodoApp.Application.DTOs;
using TodoApp.Domain.Entities;

namespace TodoApp.Application.Interfaces;

public interface ITaskRepository
{
    Task<TodoTask?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<(IReadOnlyList<TodoTask> Items, int Total)> GetPagedAsync(TaskQueryParams query, CancellationToken ct = default);
    Task AddAsync(TodoTask task, CancellationToken ct = default);
    Task UpdateAsync(TodoTask task, CancellationToken ct = default);
    Task DeleteAsync(TodoTask task, CancellationToken ct = default);
}
