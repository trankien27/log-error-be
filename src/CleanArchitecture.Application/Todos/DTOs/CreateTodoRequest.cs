namespace CleanArchitecture.Application.Todos.DTOs;

public sealed class CreateTodoRequest
{
    public string Title { get; init; } = string.Empty;
    public string? Description { get; init; }
}
