using Microsoft.Maui.Controls;

namespace MathMatrixApp.Views;

public partial class AboutPage : ContentPage
{
    public AboutPage()
    {
        InitializeComponent();
    }

    private void OnOpenMenuClicked(object sender, EventArgs e)
    {
        if (Shell.Current != null)
            Shell.Current.FlyoutIsPresented = true;
    }

    
}