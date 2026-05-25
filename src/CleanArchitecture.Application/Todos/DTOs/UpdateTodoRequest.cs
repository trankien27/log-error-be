namespace CleanArchitecture.Application.Todos.DTOs;

public sealed class UpdateTodoRequest
{
    public string Title { get; init; } = string.Empty;
    public string? Description { get; init; }
    public bool IsCompleted { get; init; }
}
