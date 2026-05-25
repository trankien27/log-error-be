using CleanArchitecture.Application.Todos.DTOs;
using CleanArchitecture.Application.Todos.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CleanArchitecture.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class TodosController : ControllerBase
{
    private readonly ITodoService _todoService;

    public TodosController(ITodoService todoService)
    {
        _todoService = todoService;
    }

    [HttpGet]
    public async Task<ActionResult> GetTodos([FromQuery] TodoQueryRequest request, CancellationToken cancellationToken)
    {
        var result = await _todoService.GetTodosAsync(request, cancellationToken);

        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<TodoDto>> GetTodoById(Guid id, CancellationToken cancellationToken)
    {
        var todo = await _todoService.GetTodoByIdAsync(id, cancellationToken);
        if (todo is null)
        {
            return NotFound();
        }

        return Ok(todo);
    }

    [HttpPost]
    public async Task<ActionResult<TodoDto>> CreateTodo(CreateTodoRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var todo = await _todoService.CreateTodoAsync(request, cancellationToken);

            return CreatedAtAction(nameof(GetTodoById), new { id = todo.Id }, todo);
        }
        catch (ArgumentException exception)
        {
            return BadRequest(new { message = exception.Message });
        }
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<TodoDto>> UpdateTodo(Guid id, UpdateTodoRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var todo = await _todoService.UpdateTodoAsync(id, request, cancellationToken);
            if (todo is null)
            {
                return NotFound();
            }

            return Ok(todo);
        }
        catch (ArgumentException exception)
        {
            return BadRequest(new { message = exception.Message });
        }
    }

    [HttpDelete("{id:guid}")]
    public async Task<ActionResult> DeleteTodo(Guid id, CancellationToken cancellationToken)
    {
        var deleted = await _todoService.DeleteTodoAsync(id, cancellationToken);
        if (!deleted)
        {
            return NotFound();
        }

        return NoContent();
    }
}
