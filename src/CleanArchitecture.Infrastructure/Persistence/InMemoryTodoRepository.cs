using System.Collections.Concurrent;
using CleanArchitecture.Application.Todos.Interfaces;
using CleanArchitecture.Domain.Entities;

namespace CleanArchitecture.Infrastructure.Persistence;

internal sealed class InMemoryTodoRepository : ITodoRepository
{
    private readonly ConcurrentDictionary<Guid, TodoItem> _todos = new();

    public InMemoryTodoRepository()
    {
        var firstTodo = TodoItem.Create("Review Clean Architecture layers", "Check API, Application, Domain, and Infrastructure boundaries.");
        _todos.TryAdd(firstTodo.Id, firstTodo);
    }

    public Task<IReadOnlyList<TodoItem>> GetAllAsync(CancellationToken cancellationToken)
    {
        IReadOnlyList<TodoItem> todos = _todos.Values.ToList();

        return Task.FromResult(todos);
    }

    public Task<TodoItem?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        _todos.TryGetValue(id, out var todo);

        return Task.FromResult(todo);
    }

    public Task AddAsync(TodoItem todo, CancellationToken cancellationToken)
    {
        _todos.TryAdd(todo.Id, todo);

        return Task.CompletedTask;
    }

    public Task UpdateAsync(TodoItem todo, CancellationToken cancellationToken)
    {
        _todos[todo.Id] = todo;

        return Task.CompletedTask;
    }

    public Task DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        _todos.TryRemove(id, out _);

        return Task.CompletedTask;
    }
}
