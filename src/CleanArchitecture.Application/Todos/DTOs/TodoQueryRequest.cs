namespace CleanArchitecture.Application.Todos.DTOs;

public sealed class TodoQueryRequest
{
    public string? Search { get; init; }
    public bool? IsCompleted { get; init; }
    public int PageNumber { get; init; } = 1;
    public int PageSize { get; init; } = 20;
}
