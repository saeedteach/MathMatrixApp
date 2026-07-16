using MathMatrixApp.Models;
using System.Collections.ObjectModel;

namespace MathMatrixApp.Models;

public class ListDataModel
{
    public ObservableCollection<ResultItem> Employees { get; set; } = new();

    public ListDataModel()
    {
        // فعلاً خالی نگه داشتم. اگر می‌خوای داده نمونه داشته باشی، uncomment کن:
        // Employees.Add(new Employee { DisplayName = "کاربر نمونه" });
    }

    // متد کمکی برای اضافه کردن کارمند
    public void AddEmployee(string displayName)
    {
        Employees.Add(new ResultItem { DisplayText = displayName });
    }
}