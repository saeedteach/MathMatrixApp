using Microsoft.Maui.Controls;
using System;
using System.IO;

namespace MathMatrixApp;

public partial class App : Application
{
    public static string FolderPath { get; private set; } = string.Empty;

    public App()
    {
        InitializeComponent();

        // مسیر ذخیره‌سازی محلی (برای ذخیره تصاویر لاگ‌تکس و ...)
        FolderPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData));
    }

    // روش صحیح در .NET MAUI برای تنظیم صفحه اصلی
    protected override Window CreateWindow(IActivationState? activationState)
    {
        return new Window(new AppShell());
    }

    protected override void OnStart()
    {
        // هنگام شروع برنامه
    }

    protected override void OnSleep()
    {
        // وقتی برنامه به پس‌زمینه می‌رود
    }

    protected override void OnResume()
    {
        // وقتی برنامه از پس‌زمینه برمی‌گردد
    }
}