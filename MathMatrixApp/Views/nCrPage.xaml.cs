using MathMatrixApp.ViewModels;
using System;
using Microsoft.Maui.Controls;

namespace MathMatrixApp.Views
{
    public partial class nCrPage : ContentPage
    {
        public nCrPage()
        {
            InitializeComponent();
            // انتصاب دادن لایه ویومدل به کانتکست اتصالات صفحه به صورت استاندارد
            BindingContext = new nCrViewModel();
        }

        private async void OnShowLatexClicked(object sender, EventArgs e)
        {
            if (BindingContext is nCrViewModel viewModel)
            {
                if (viewModel.CalculatedCombinations == null)
                {
                    ShowMessage("ابتدا باید اطلاعات مورد نظر را وارد کرده و دکمه محاسبه را بزنید.");
                    return;
                }

                // دریافت کدهای لاتکس بهینه‌سازی شده از ViewModel
                string latexOutput = viewModel.GenerateLatexRepresentation();

                // ناوبری ایمن و روان به رندرر مرکزی پروژه جهت رندر شکیل KaTeX
                await Navigation.PushAsync(new LatexPreviewPage(latexOutput));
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