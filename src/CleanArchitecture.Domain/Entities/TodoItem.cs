namespace CleanArchitecture.Domain.Entities;

public sealed class TodoItem
{
    public Guid Id { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public bool IsCompleted { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset? CompletedAt { get; private set; }

    private TodoItem()
    {
    }

    public static TodoItem Create(string title, string? description)
    {
        return new TodoItem
        {
            Id = Guid.NewGuid(),
            Title = title.Trim(),
            Description = NormalizeOptionalText(description),
            CreatedAt = DateTimeOffset.UtcNow
        };
    }

    public void Update(string title, string? description)
    {
        Title = title.Trim();
        Description = NormalizeOptionalText(description);
    }

    public void MarkCompleted()
    {
        if (IsCompleted)
        {
            return;
        }

        IsCompleted = true;
        CompletedAt = DateTimeOffset.UtcNow;
    }

    public void MarkIncomplete()
    {
        IsCompleted = false;
        CompletedAt = null;
    }

    private static string? NormalizeOptionalText(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }
}
