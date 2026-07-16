namespace MathMatrixApp.Models;

public record Item
{
    public string? Id { get; init; }
    public string? Text { get; init; }
    public string? Description { get; init; }

    // اگر نیاز به تاریخ یا وضعیت داشتی:
    // public DateTime CreatedAt { get; init; } = DateTime.Now;
}