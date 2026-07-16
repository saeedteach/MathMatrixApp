using MathMatrixApp.Helpers;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Maui.Controls;

namespace MathMatrixApp.ViewModels
{
    public class SubSetViewModel : BaseViewModel
    {
        // ورودی اعضای مجموعه
        private string _entryText = string.Empty;
        public string EntryText
        {
            get => _entryText;
            set => SetProperty(ref _entryText, value);
        }

        // وضعیت و پیام‌های راهنما
        private string _statusMessage = "منتظر ورود اعضای مجموعه...";
        public string StatusMessage
        {
            get => _statusMessage;
            set => SetProperty(ref _statusMessage, value);
        }

        // خروجی‌های نهایی جهت ساخت فایل LaTeX
        public List<string>? CalculatedSubsets { get; private set; }
        public int NValue { get; private set; }

        public Command CalculateSubsetsCommand { get; }

        public SubSetViewModel()
        {
            CalculateSubsetsCommand = new Command(ExecuteCalculateSubsets);
        }

        private void ExecuteCalculateSubsets()
        {
            if (string.IsNullOrWhiteSpace(EntryText))
            {
                StatusMessage = "لطفاً اعضای مجموعه را وارد کنید.";
                CalculatedSubsets = null;
                return;
            }

            try
            {
                // حذف کاراکترهای تکراری برای به دست آوردن مجموعه ریاضی معتبر
                string input = new string(EntryText.Trim().Distinct().ToArray());
                int n = input.Length;

                if (n > 15) // سقف برای جلوگیری از کرش حافظه
                {
                    StatusMessage = "به دلیل حجم بالای محاسبات، طول مجموعه حداکثر باید ۱۵ کاراکتر باشد.";
                    CalculatedSubsets = null;
                    return;
                }

                NValue = n;
                CalculatedSubsets = new List<string>();

                int totalSubsets = 1 << n; // 2^n

                for (int i = 0; i < totalSubsets; i++)
                {
                    var subsetBuilder = new StringBuilder();
                    for (int j = 0; j < n; j++)
                    {
                        if ((i & (1 << j)) != 0)
                        {
                            subsetBuilder.Append(input[j]);
                            subsetBuilder.Append(", ");
                        }
                    }

                    string resultStr = subsetBuilder.ToString();
                    if (resultStr.EndsWith(", "))
                        resultStr = resultStr.Substring(0, resultStr.Length - 2);

                    CalculatedSubsets.Add("{ " + resultStr + " }");
                }

                StatusMessage = "زیرمجموعه‌ها با موفقیت محاسبه شدند. کلید نمایش بصری را لمس کنید.";
            }
            catch (Exception ex)
            {
                StatusMessage = $"خطا در پردازش: {ex.Message}";
                CalculatedSubsets = null;
            }
        }

        /// <summary>
        /// تولید کدهای فرانت‌اند LaTeX برای پاس دادن به رندرر مرکزی LatexPreviewPage
        /// </summary>
        public string GenerateLatexRepresentation()
        {
            if (CalculatedSubsets == null)
                return "<p style='color:#FF6B6B; text-align:center;'>ابتدا محاسبات را با موفقیت انجام دهید.</p>";

            var sb = new StringBuilder();

            // فرمول ریاضی تعداد زیرمجموعه‌ها (2^n)
            string formulaLatex = $"|P(S)| = 2^{{{NValue}}} = {CalculatedSubsets.Count}";
            sb.AppendLine("<h3>فرمول و نتیجه نهایی تعداد زیرمجموعه‌ها:</h3>");
            sb.AppendLine($"$$ {formulaLatex} $$");
            sb.AppendLine("<hr style='border-color:#2A4B7C; margin:20px 0;'>");

            // فرمول‌بندی و شکستن اصولی سطرها برای خوانایی عالی در نمایشگرهای موبایل
            var latexSubsets = new StringBuilder("\\{ ");
            for (int i = 0; i < CalculatedSubsets.Count; i++)
            {
                // تبدیل { a, b } به \text{\{ a, b \}} برای نمایش صحیح
                string clean = CalculatedSubsets[i]
                    .Replace("{", "\\{")
                    .Replace("}", "\\}");

                latexSubsets.Append($"\\text{{{clean}}}");

                if (i < CalculatedSubsets.Count - 1)
                {
                    latexSubsets.Append(", \\, ");
                    // شکستن سطر پس از هر ۵ مورد
                    if ((i + 1) % 5 == 0)
                        latexSubsets.Append(" \\\\ ");
                }
            }
            latexSubsets.Append(" \\}");

            sb.AppendLine("<h3>مجموعه تمام زیرمجموعه‌ها (مجموعه توانی):</h3>");
            sb.AppendLine($"$$ {latexSubsets} $$");

            return sb.ToString();
        }
    }
}