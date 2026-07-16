using MathMatrixApp.Helpers;
using MathMatrixApp.Services;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Maui.Controls;

namespace MathMatrixApp.ViewModels
{
    public class permutationViewModel : BaseViewModel
    {
        private readonly PermutationService _permutationService = new PermutationService();

        // ورودی رشته اصلی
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

        public Command CalculateCommand { get; }

        public permutationViewModel()
        {
            CalculateCommand = new Command(ExecuteCalculation);
        }

        private void ExecuteCalculation()
        {
            if (string.IsNullOrWhiteSpace(StringInput))
            {
                StatusMessage = "لطفاً رشته ورودی را وارد کنید.";
                CalculatedPermutations = null;
                return;
            }

            try
            {
                string input = StringInput.Trim();
                int n = input.Length;

                NValue = n;

                // فراخوانی متد سرویس جایگشت کامل
                CalculatedPermutations = _permutationService.GetAllPermutations(input);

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

            // فرمول ریاضی جایگشت کامل
            string formulaLatex = $"P({NValue}, {NValue}) = {NValue}! = {CalculatedPermutations.Count}";

            sb.AppendLine("<h3>فرمول و حاصل جایگشت کامل:</h3>");
            sb.AppendLine($"$$ {formulaLatex} $$");
            sb.AppendLine("<hr style='border-color:#2A4B7C; margin:20px 0;'>");

            // مرتب‌سازی خروجی جایگشت‌ها با شکست سطر هوشمند
            var latexPermutations = new StringBuilder("\\{ ");
            for (int i = 0; i < CalculatedPermutations.Count; i++)
            {
                latexPermutations.Append($"\\text{{{CalculatedPermutations[i]}}}");

                if (i < CalculatedPermutations.Count - 1)
                {
                    latexPermutations.Append(", \\, ");

                    // شکستن سطر پس از هر ۵ جایگشت
                    if ((i + 1) % 5 == 0)
                    {
                        latexPermutations.Append(" \\\\ ");
                    }
                }
            }
            latexPermutations.Append(" \\}");

            sb.AppendLine("<h3>مجموعه تمامی جایگشت‌های کامل حاصل شده:</h3>");
            sb.AppendLine($"$$ {latexPermutations} $$");

            return sb.ToString();
        }
    }
}