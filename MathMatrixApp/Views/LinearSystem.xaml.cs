using MathMatrixApp.ViewModels;
using System;
using Microsoft.Maui.Controls;

namespace MathMatrixApp.Views
{
    public partial class LinearSystem : ContentPage
    {
        public LinearSystem()
        {
            InitializeComponent();
            // مطمئن شوید BindingContext مقداردهی شده است (اگر از قبل انجام نداده‌اید)
            BindingContext = new LinearSystemViewModel();
        }

        private async void OnShowLatexClicked(object sender, EventArgs e)
        {
            if (BindingContext is LinearSystemViewModel viewModel)
            {
                // تولید کد لاگ‌تکس بر اساس مقادیر محاسبه شده در ویومدل
                string latexCode = viewModel.GenerateLatexRepresentation();

                // هدایت کاربر به صفحه پیش‌نمایش
                await Navigation.PushAsync(new LatexPreviewPage(latexCode));
            }
        }

        private void OnCloseButtonClicked(object sender, EventArgs e)
        {
            aboutText.IsVisible = false;
        }
    }
}