using CleanArchitecture.Application.Common.Models;
using CleanArchitecture.Application.Todos.DTOs;
using CleanArchitecture.Application.Todos.Interfaces;
using CleanArchitecture.Application.Todos.Mappers;
using CleanArchitecture.Domain.Entities;

namespace CleanArchitecture.Application.Todos.Services;

internal sealed class TodoService : ITodoService
{
    private const int MaxPageSize = 100;
    private readonly ITodoRepository _todoRepository;

    public TodoService(ITodoRepository todoRepository)
    {
        _todoRepository = todoRepository;
    }

    public async Task<PagedResult<TodoDto>> GetTodosAsync(TodoQueryRequest request, CancellationToken cancellationToken)
    {
        var pageNumber = request.PageNumber < 1 ? 1 : request.PageNumber;
        var pageSize = request.PageSize is < 1 or > MaxPageSize ? 20 : request.PageSize;

        var todos = await _todoRepository.GetAllAsync(cancellationToken);
        var query = todos.AsEnumerable();

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search.Trim();
            query = query.Where(todo =>
                todo.Title.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                (todo.Description?.Contains(search, StringComparison.OrdinalIgnoreCase) ?? false));
        }

        if (request.IsCompleted.HasValue)
        {
            query = query.Where(todo => todo.IsCompleted == request.IsCompleted.Value);
        }

        var filteredTodos = query
            .OrderByDescending(todo => todo.CreatedAt)
            .ToList();

        return new PagedResult<TodoDto>
        {
            Items = filteredTodos
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(TodoMapper.ToDto)
                .ToList(),
            TotalCount = filteredTodos.Count,
            PageNumber = pageNumber,
            PageSize = pageSize
        };
    }

    public async Task<TodoDto?> GetTodoByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var todo = await _todoRepository.GetByIdAsync(id, cancellationToken);

        return todo is null ? null : TodoMapper.ToDto(todo);
    }

    public async Task<TodoDto> CreateTodoAsync(CreateTodoRequest request, CancellationToken cancellationToken)
    {
        ValidateTitle(request.Title);

        var todo = TodoItem.Create(request.Title, request.Description);

        await _todoRepository.AddAsync(todo, cancellationToken);

        return TodoMapper.ToDto(todo);
    }

    public async Task<TodoDto?> UpdateTodoAsync(Guid id, UpdateTodoRequest request, CancellationToken cancellationToken)
    {
        ValidateTitle(request.Title);

        var todo = await _todoRepository.GetByIdAsync(id, cancellationToken);
        if (todo is null)
        {
            return null;
        }

        todo.Update(request.Title, request.Description);

        if (request.IsCompleted)
        {
            todo.MarkCompleted();
        }
        else
        {
            todo.MarkIncomplete();
        }

        await _todoRepository.UpdateAsync(todo, cancellationToken);

        return TodoMapper.ToDto(todo);
    }

    public async Task<bool> DeleteTodoAsync(Guid id, CancellationToken cancellationToken)
    {
        var todo = await _todoRepository.GetByIdAsync(id, cancellationToken);
        if (todo is null)
        {
            return false;
        }

        await _todoRepository.DeleteAsync(id, cancellationToken);

        return true;
    }

    private static void ValidateTitle(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("Todo title is required.", nameof(title));
        }
    }
}
