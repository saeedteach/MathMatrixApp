using MathMatrixApp.ViewModels;
using Microsoft.Maui.Controls;
using System;

namespace MathMatrixApp.Views
{
    public partial class SubSet : ContentPage
    {
        public SubSet()
        {
            InitializeComponent();
            BindingContext = new SubSetViewModel();
        }

        private async void OnShowLatexClicked(object sender, EventArgs e)
        {
            if (BindingContext is SubSetViewModel viewModel)
            {
                if (viewModel.CalculatedSubsets == null)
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