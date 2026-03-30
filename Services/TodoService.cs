using MyFirstApi.Models;

namespace MyFirstApi.Services;

/// <summary>
/// Todo 服務實作（記憶體暫存）
/// </summary>
public class TodoService : ITodoService
{
    private readonly List<TodoItem> _todos = new();
    private int _nextId = 1;

    public Task<List<TodoItem>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return Task.FromResult(_todos.ToList());
    }

    public Task<TodoItem> AddAsync(TodoItem item, CancellationToken cancellationToken = default)
    {
        item.Id = _nextId++;
        item.CreatedAt = DateTime.UtcNow;
        _todos.Add(item);
        return Task.FromResult(item);
    }
}