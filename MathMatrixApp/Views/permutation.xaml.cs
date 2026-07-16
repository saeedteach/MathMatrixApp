using MathMatrixApp.ViewModels;
using System;
using Microsoft.Maui.Controls;

namespace MathMatrixApp.Views
{
    public partial class permutation : ContentPage
    {
        public permutation()
        {
            InitializeComponent();

            // انتساب دادن نمونه کلاس ویومدل به کانتکست صفحه
            BindingContext = new permutationViewModel();
        }

        private async void OnShowLatexClicked(object sender, EventArgs e)
        {
            if (BindingContext is permutationViewModel viewModel)
            {
                if (viewModel.CalculatedPermutations == null)
                {
                    ShowMessage("ابتدا اطلاعات مربوطه را کامل کرده و دکمه محاسبه را لمس کنید.");
                    return;
                }

                // استخراج نتایج نهایی با قالب لاتکس تمیز
                string latexOutput = viewModel.GenerateLatexRepresentation();

                // هدایت کاربر به صفحه رندرر سراسری برنامه جهت پردازش ایمن KaTeX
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