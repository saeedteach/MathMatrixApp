using SQLite;


namespace MathMatrixApp.Models;

public class SavedMatrix
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public int Rows { get; set; }
    public int Columns { get; set; }

    /// <summary>
    /// داده ماتریس به صورت JSON ذخیره می‌شود
    /// </summary>
    public string DataJson { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public string? Description { get; set; }
}