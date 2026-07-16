using Microsoft.Maui.Controls;
using System.Windows.Input;

namespace MathMatrixApp
{
    public partial class AppShell : Shell
    {
        // دستور هدایت کاربر به صفحه مورد نظر
        public ICommand NavigationCommand { get; }

        public AppShell()
        {
            InitializeComponent();

            NavigationCommand = new Command<string>(async (route) =>
            {
                if (!string.IsNullOrEmpty(route))
                {
                    // بررسی اینکه آیا کاربر از قبل روی همین صفحه حضور دارد یا خیر
                    string currentRoute = CurrentState?.Location?.OriginalString;

                    if (currentRoute != null && currentRoute.EndsWith(route))
                    {
                        // اگر کاربر روی همین صفحه بود، فقط منو را می‌بندیم تا تجربه کاربری روان باشد
                        FlyoutIsPresented = false;
                    }
                    else
                    {
                        // ۱. رفتن به مسیر صفحه کلیک شده جدید
                        await GoToAsync($"///{route}");

                        // ۲. بستن خودکار منوی شناور پس از جابه‌جایی موفق
                        FlyoutIsPresented = false;
                    }
                }
            });

            BindingContext = this;
        }
    }
}