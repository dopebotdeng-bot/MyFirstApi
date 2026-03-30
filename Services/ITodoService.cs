using MyFirstApi.Models;

namespace MyFirstApi.Services;

/// <summary>
/// Todo 服務介面
/// </summary>
public interface ITodoService
{
    /// <summary>
    /// 取得所有 Todo 項目
    /// </summary>
    Task<List<TodoItem>> GetAllAsync(CancellationToken cancellationToken = default);
    
    /// <summary>
    /// 新增 Todo 項目
    /// </summary>
    Task<TodoItem> AddAsync(TodoItem item, CancellationToken cancellationToken = default);
}