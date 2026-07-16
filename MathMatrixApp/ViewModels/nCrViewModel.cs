using MathMatrixApp.Helpers;
using MathMatrixApp.Services;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Maui.Controls;

namespace MathMatrixApp.ViewModels
{
    public class nCrViewModel : BaseViewModel
    {
        private readonly PermutationService _permutationService = new PermutationService();

        // ورودی مقدار r
        private string _rInput = string.Empty;
        public string RInput
        {
            get => _rInput;
            set => SetProperty(ref _rInput, value);
        }

        // ورودی رشته اصلی (n)
        private string _stringInput = string.Empty;
        public string StringInput
        {
            get => _stringInput;
            set => SetProperty(ref _stringInput, value);
        }

        // وضعیت و پیام‌های راهنما
        private string _statusMessage = "منتظر ورود اطلاعات و انجام محاسبات...";
        public string StatusMessage
        {
            get => _statusMessage;
            set => SetProperty(ref _statusMessage, value);
        }

        // خروجی‌های نهایی جهت ساخت فایل LaTeX
        public List<string>? CalculatedCombinations { get; private set; }
        public int NValue { get; private set; }
        public int RValue { get; private set; }

        public Command CalculateCommand { get; }

        public nCrViewModel()
        {
            CalculateCommand = new Command(ExecuteCalculation);
        }

        private void ExecuteCalculation()
        {
            if (string.IsNullOrWhiteSpace(StringInput) || string.IsNullOrWhiteSpace(RInput))
            {
                StatusMessage = "لطفاً مقدار r و رشته ورودی را وارد کنید.";
                CalculatedCombinations = null;
                return;
            }

            try
            {
                string input = StringInput.Trim();
                int r = int.Parse(RInput);
                int n = input.Length;

                if (r < 0 || r > n)
                {
                    StatusMessage = "خطا: مقدار r باید بزرگتر یا مساوی صفر و کوچکتر یا مساوی طول رشته (n) باشد.";
                    CalculatedCombinations = null;
                    return;
                }

                NValue = n;
                RValue = r;

                // فراخوانی متد سرویس برای تولید ترکیب‌ها
                CalculatedCombinations = _permutationService.GetCombinations(input, r);
                StatusMessage = "محاسبه ترکیب‌ها با موفقیت انجام شد. کلید نمایش بصری را لمس کنید.";
            }
            catch (Exception ex)
            {
                StatusMessage = $"خطا در انجام محاسبات: {ex.Message}";
                CalculatedCombinations = null;
            }
        }

        /// <summary>
        /// تولید کدهای فرانت‌اند LaTeX برای پاس دادن به رندرر مرکزی LatexPreviewPage
        /// </summary>
        public string GenerateLatexRepresentation()
        {
            if (CalculatedCombinations == null)
                return "<p style='color:#FF6B6B; text-align:center;'>ابتدا محاسبات را با موفقیت انجام دهید.</p>";

            var sb = new StringBuilder();

            // فرمول ریاضی انتخاب (nCr)
            string formulaLatex = $"\\binom{{{NValue}}}{{{RValue}}} = \\frac{{{NValue}!}}{{{RValue}!({NValue}-{RValue})!}} = {CalculatedCombinations.Count}";
            sb.AppendLine("<h3>فرمول و نتیجه نهایی ترکیب (nCr):</h3>");
            sb.AppendLine($"$$ {formulaLatex} $$");

            sb.AppendLine("<hr style='border-color:#2A4B7C; margin:20px 0;'>");

            // فرمول‌بندی و شکستن اصولی سطرها برای خوانایی عالی در نمایشگرهای موبایل
            var latexCombinations = new StringBuilder("\\{ ");
            for (int i = 0; i < CalculatedCombinations.Count; i++)
            {
                latexCombinations.Append($"\\text{{{CalculatedCombinations[i]}}}");
                if (i < CalculatedCombinations.Count - 1)
                {
                    latexCombinations.Append(", \\, ");
                    // شکستن سطر پس از هر ۵ مورد جهت جلوگیری از بیرون زدن متن از کادر صفحه گوشی
                    if ((i + 1) % 5 == 0)
                    {
                        latexCombinations.Append(" \\\\ ");
                    }
                }
            }
            latexCombinations.Append(" \\}");

            sb.AppendLine($"<h3>مجموعه تمام ترکیب‌های {RValue} تایی حاصل شده:</h3>");
            sb.AppendLine($"$$ {latexCombinations} $$");

            return sb.ToString();
        }
    }
}