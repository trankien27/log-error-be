using CleanArchitecture.Application.Common.Models;
using CleanArchitecture.Application.Todos.DTOs;

namespace CleanArchitecture.Application.Todos.Interfaces;

public interface ITodoService
{
    Task<PagedResult<TodoDto>> GetTodosAsync(TodoQueryRequest request, CancellationToken cancellationToken);
    Task<TodoDto?> GetTodoByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<TodoDto> CreateTodoAsync(CreateTodoRequest request, CancellationToken cancellationToken);
    Task<TodoDto?> UpdateTodoAsync(Guid id, UpdateTodoRequest request, CancellationToken cancellationToken);
    Task<bool> DeleteTodoAsync(Guid id, CancellationToken cancellationToken);
}
