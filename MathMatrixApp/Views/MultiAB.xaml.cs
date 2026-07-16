using MathMatrixApp.ViewModels;
using System;
using Microsoft.Maui.Controls;

namespace MathMatrixApp.Views
{
    public partial class MultiAB : ContentPage
    {
        public MultiAB()
        {
            InitializeComponent();
            // اتصال به ویومدل به روش استاندارد معماری MVVM
            BindingContext = new MultiABViewModel();
        }

        private async void OnShowLatexClicked(object sender, EventArgs e)
        {
            if (BindingContext is MultiABViewModel viewModel)
            {
                if (viewModel.MatrixA == null || viewModel.MatrixB == null)
                {
                    ShowMessage("ابتدا باید ماتریس‌های A و B را ثبت و محاسبه کنید.");
                    return;
                }

                // تولید کد لاتکس تجمیع شده از مقادیر محاسبه شده در ویومدل
                string latexCode = viewModel.GenerateLatexRepresentation();

                // هدایت کاربر به صفحه نمایش مشترک و رندرر مرکزی پروژه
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