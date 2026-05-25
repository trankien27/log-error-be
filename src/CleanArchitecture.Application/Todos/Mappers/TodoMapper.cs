using CleanArchitecture.Application.Todos.DTOs;
using CleanArchitecture.Domain.Entities;

namespace CleanArchitecture.Application.Todos.Mappers;

public static class TodoMapper
{
    public static TodoDto ToDto(TodoItem todo)
    {
        return new TodoDto
        {
            Id = todo.Id,
            Title = todo.Title,
            Description = todo.Description,
            IsCompleted = todo.IsCompleted,
            CreatedAt = todo.CreatedAt,
            CompletedAt = todo.CompletedAt
        };
    }
}
