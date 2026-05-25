using CleanArchitecture.Domain.Entities;

namespace CleanArchitecture.Application.Todos.Interfaces;

public interface ITodoRepository
{
    Task<IReadOnlyList<TodoItem>> GetAllAsync(CancellationToken cancellationToken);
    Task<TodoItem?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task AddAsync(TodoItem todo, CancellationToken cancellationToken);
    Task UpdateAsync(TodoItem todo, CancellationToken cancellationToken);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken);
}
