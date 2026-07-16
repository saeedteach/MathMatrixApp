using SQLite;

namespace MathMatrixApp.Models;

public class CalculationHistory
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    /// <summary>
    /// عنوان محاسبه (مثال: ضرب ماتریس A در B)
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// نوع عملیات
    /// </summary>
    public string Operation { get; set; } = string.Empty;

    /// <summary>
    /// فرمول لاگ‌تکس ورودی
    /// </summary>
    public string InputLatex { get; set; } = string.Empty;

    /// <summary>
    /// فرمول لاگ‌تکس نتیجه
    /// </summary>
    public string ResultLatex { get; set; } = string.Empty;

    /// <summary>
    /// مسیر تصویر خروجی لاگ‌تکس (PNG)
    /// </summary>
    public string? ResultImagePath { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    /// <summary>
    /// توضیحات کاربر (اختیاری)
    /// </summary>
    public string? Notes { get; set; }
}