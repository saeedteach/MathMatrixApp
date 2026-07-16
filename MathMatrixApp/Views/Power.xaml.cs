using MathMatrixApp.ViewModels;
using System;
using Microsoft.Maui.Controls;

namespace MathMatrixApp.Views
{
    public partial class Power : ContentPage
    {
        public Power()
        {
            InitializeComponent();
            // مقداردهی اولیه BindingContext به روش استاندارد معماری MVVM
            BindingContext = new PowerViewModel();
        }

        // ناوبری و هدایت اطلاعات خروجی به صفحه پیش‌نمایش لاتک سراسری پروژه
        private async void OnShowLatexClicked(object sender, EventArgs e)
        {
            if (BindingContext is PowerViewModel viewModel)
            {
                if (viewModel.MatrixA == null)
                {
                    ShowMessage("ابتدا مقادیر ماتریس را پر کرده و دکمه محاسبه را بزنید.");
                    return;
                }

                // تولید پکیج متنی کد لاگ‌تکس بر اساس داده‌های محاسبه شده در ویومدل
                string latexCode = viewModel.GenerateLatexRepresentation();

                // هدایت کاربر به صفحه نمایش مشترک پروژه
                await Navigation.PushAsync(new LatexPreviewPage(latexCode));
            }
        }

        private void ShowMessage(string message)
        {
            Sp.Text = message;
            Gr.Height = GridLength.Auto;
            aboutText.IsVisible = true;
        }

        private void OnCloseButtonClicked(object sender, EventArgs e)
        {
            Gr.Height = 0;
            aboutText.IsVisible = false;
        }
    }
}