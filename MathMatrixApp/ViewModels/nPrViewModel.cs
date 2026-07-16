using MathMatrixApp.Helpers;
using MathMatrixApp.Services;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Maui.Controls;

namespace MathMatrixApp.ViewModels
{
    public class nPrViewModel : BaseViewModel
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

        // پیام وضعیت محاسبات
        private string _statusMessage = "منتظر ورود اطلاعات و محاسبه جایگشت‌ها...";
        public string StatusMessage
        {
            get => _statusMessage;
            set => SetProperty(ref _statusMessage, value);
        }

        // خروجی‌های محاسباتی جهت فرستادن به رندرر
        public List<string>? CalculatedPermutations { get; private set; }
        public int NValue { get; private set; }
        public int RValue { get; private set; }

        public Command CalculateCommand { get; }

        public nPrViewModel()
        {
            CalculateCommand = new Command(ExecuteCalculation);
        }

        private void ExecuteCalculation()
        {
            if (string.IsNullOrWhiteSpace(StringInput) || string.IsNullOrWhiteSpace(RInput))
            {
                StatusMessage = "لطفاً مقدار r و رشته ورودی را وارد کنید.";
                CalculatedPermutations = null;
                return;
            }

            try
            {
                string input = StringInput.Trim();
                int r = int.Parse(RInput);
                int n = input.Length;

                if (r < 0 || r > n)
                {
                    StatusMessage = "خطا: مقدار r نمی‌تواند منفی یا بیشتر از طول رشته باشد.";
                    CalculatedPermutations = null;
                    return;
                }

                NValue = n;
                RValue = r;

                // فراخوانی متد سرویس جایگشت
                CalculatedPermutations = _permutationService.GetPermutations(input, r);
                StatusMessage = "جایگشت‌ها با موفقیت محاسبه شدند. کلید نمایش بصری را لمس کنید.";
            }
            catch (Exception ex)
            {
                StatusMessage = $"خطا در انجام محاسبات: {ex.Message}";
                CalculatedPermutations = null;
            }
        }

        /// <summary>
        /// تولید فرمول‌های نهایی LaTeX جهت ارسال به رندرر مرکزی
        /// </summary>
        public string GenerateLatexRepresentation()
        {
            if (CalculatedPermutations == null)
                return "<p style='color:#FF6B6B; text-align:center;'>ابتدا محاسبات را با موفقیت انجام دهید.</p>";

            var sb = new StringBuilder();

            // فرمول ریاضی جایگشت nPr
            string formulaLatex = $"P({NValue}, {RValue}) = \\frac{{{NValue}!}}{{({NValue}-{RValue})!}} = {CalculatedPermutations.Count}";
            sb.AppendLine("<h3>فرمول و حاصل جایگشت (nPr):</h3>");
            sb.AppendLine($"$$ {formulaLatex} $$");

            sb.AppendLine("<hr style='border-color:#2A4B7C; margin:20px 0;'>");

            // مرتب‌سازی خروجی جایگشت‌ها با شکست سطر هوشمند در نمایشگرهای موبایل
            var latexPermutations = new StringBuilder("\\{ ");
            for (int i = 0; i < CalculatedPermutations.Count; i++)
            {
                latexPermutations.Append($"\\text{{{CalculatedPermutations[i]}}}");
                if (i < CalculatedPermutations.Count - 1)
                {
                    latexPermutations.Append(", \\, ");
                    // شکستن سطر پس از هر ۵ جایگشت برای خوانایی کامل
                    if ((i + 1) % 5 == 0)
                    {
                        latexPermutations.Append(" \\\\ ");
                    }
                }
            }
            latexPermutations.Append(" \\}");

            sb.AppendLine($"<h3>مجموعه تمامی جایگشت‌های {RValue} تایی حاصل شده:</h3>");
            sb.AppendLine($"$$ {latexPermutations} $$");

            return sb.ToString();
        }
    }
}