using Microsoft.AspNetCore.Mvc;
using MyFirstApi.Models;
using MyFirstApi.Services;

namespace MyFirstApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TodoController : ControllerBase
{
    private readonly ITodoService _todoService;

    public TodoController(ITodoService todoService)
    {
        _todoService = todoService;
    }

    /// <summary>
    /// 取得所有 Todo 項目
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<List<TodoItem>>> GetAll(CancellationToken cancellationToken)
    {
        var todos = await _todoService.GetAllAsync(cancellationToken);
        return Ok(todos);
    }

    /// <summary>
    /// 新增 Todo 項目
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<TodoItem>> Add([FromBody] TodoItem item, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(item.Title))
        {
            return BadRequest(new { error = "Title is required" });
        }

        var created = await _todoService.AddAsync(item, cancellationToken);
        return CreatedAtAction(nameof(GetAll), new { id = created.Id }, created);
    }
}