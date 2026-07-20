using Microsoft.EntityFrameworkCore;
using TodoApp.Application.DTOs;
using TodoApp.Application.Interfaces;
using TodoApp.Domain.Entities;
using TodoApp.Infrastructure.Data;

namespace TodoApp.Infrastructure.Repositories;

public class TaskRepository : ITaskRepository
{
    private readonly AppDbContext _context;

    public TaskRepository(AppDbContext context)
    {
        _context = context;
    }

    public Task<TodoTask?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => _context.Tasks.FirstOrDefaultAsync(t => t.Id == id, ct);

    public async Task<(IReadOnlyList<TodoTask> Items, int Total)> GetPagedAsync(TaskQueryParams query, CancellationToken ct = default)
    {
        var tasks = _context.Tasks.AsNoTracking().AsQueryable();

        if (query.Status.HasValue)
            tasks = tasks.Where(t => t.Status == query.Status.Value);

        if (query.Priority.HasValue)
            tasks = tasks.Where(t => t.Priority == query.Priority.Value);

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var term = $"%{query.Search.Trim()}%";
            tasks = tasks.Where(t =>
                EF.Functions.Like(t.Title, term) ||
                (t.Description != null && EF.Functions.Like(t.Description, term)));
        }

        tasks = ApplySort(tasks, query.SortBy, query.Desc);

        var total = await tasks.CountAsync(ct);
        var items = await tasks
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToListAsync(ct);

        return (items, total);
    }

    public async Task AddAsync(TodoTask task, CancellationToken ct = default)
    {
        _context.Tasks.Add(task);
        await _context.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(TodoTask task, CancellationToken ct = default)
    {
        _context.Tasks.Update(task);
        await _context.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(TodoTask task, CancellationToken ct = default)
    {
        _context.Tasks.Remove(task);
        await _context.SaveChangesAsync(ct);
    }

    private static IQueryable<TodoTask> ApplySort(IQueryable<TodoTask> source, string sortBy, bool desc)
        => (sortBy.ToLowerInvariant(), desc) switch
        {
            ("title", false)    => source.OrderBy(t => t.Title),
            ("title", true)     => source.OrderByDescending(t => t.Title),
            ("duedate", false)  => source.OrderBy(t => t.DueDate == null).ThenBy(t => t.DueDate),
            ("duedate", true)   => source.OrderBy(t => t.DueDate == null).ThenByDescending(t => t.DueDate),
            ("priority", false) => source.OrderBy(t => t.Priority),
            ("priority", true)  => source.OrderByDescending(t => t.Priority),
            (_, false)          => source.OrderBy(t => t.CreatedAt),
            _                   => source.OrderByDescending(t => t.CreatedAt)
        };
}
