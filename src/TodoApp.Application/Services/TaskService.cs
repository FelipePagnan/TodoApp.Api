using TodoApp.Application.DTOs;
using TodoApp.Application.Exceptions;
using TodoApp.Application.Interfaces;
using TodoApp.Domain.Entities;
using TodoApp.Domain.Enums;

namespace TodoApp.Application.Services;

public class TaskService : ITaskService
{
    private readonly ITaskRepository _repository;

    public TaskService(ITaskRepository repository)
    {
        _repository = repository;
    }

    public async Task<TaskResponse> CreateAsync(CreateTaskRequest request, CancellationToken ct = default)
    {
        var task = new TodoTask(request.Title, request.Description, request.Priority, request.DueDate);
        await _repository.AddAsync(task, ct);
        return ToResponse(task);
    }

    public async Task<TaskResponse> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var task = await GetOrThrowAsync(id, ct);
        return ToResponse(task);
    }

    public async Task<PagedResult<TaskResponse>> GetAllAsync(TaskQueryParams query, CancellationToken ct = default)
    {
        var normalized = query with
        {
            Page = Math.Max(1, query.Page),
            PageSize = Math.Clamp(query.PageSize, 1, 100)
        };

        var (items, total) = await _repository.GetPagedAsync(normalized, ct);
        var totalPages = (int)Math.Ceiling(total / (double)normalized.PageSize);

        return new PagedResult<TaskResponse>(
            items.Select(ToResponse).ToList(),
            normalized.Page,
            normalized.PageSize,
            total,
            totalPages
        );
    }

    public async Task<TaskResponse> UpdateAsync(Guid id, UpdateTaskRequest request, CancellationToken ct = default)
    {
        var task = await GetOrThrowAsync(id, ct);
        task.Update(request.Title, request.Description, request.Priority, request.DueDate);
        await _repository.UpdateAsync(task, ct);
        return ToResponse(task);
    }

    public async Task<TaskResponse> ChangeStatusAsync(Guid id, TodoStatus status, CancellationToken ct = default)
    {
        var task = await GetOrThrowAsync(id, ct);
        task.ChangeStatus(status);
        await _repository.UpdateAsync(task, ct);
        return ToResponse(task);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var task = await GetOrThrowAsync(id, ct);
        await _repository.DeleteAsync(task, ct);
    }

    private async Task<TodoTask> GetOrThrowAsync(Guid id, CancellationToken ct)
    {
        return await _repository.GetByIdAsync(id, ct)
            ?? throw new NotFoundException($"Tarefa com id '{id}' não encontrada.");
    }

    private static TaskResponse ToResponse(TodoTask t) => new(
        t.Id, t.Title, t.Description, t.Status, t.Priority, t.DueDate,
        t.CreatedAt, t.UpdatedAt, t.CompletedAt,
        IsOverdue: t.DueDate.HasValue && t.Status != TodoStatus.Done && t.DueDate.Value.Date < DateTime.UtcNow.Date
    );
}
