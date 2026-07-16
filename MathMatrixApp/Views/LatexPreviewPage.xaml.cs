using Microsoft.Maui.Controls;
using System;
using System.IO;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace MathMatrixApp.Views
{
    public partial class LatexPreviewPage : ContentPage
    {
        private readonly string _latexCode;

        public LatexPreviewPage(string latexCode)
        {
            InitializeComponent();
            _latexCode = latexCode ?? string.Empty;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await LoadLatexAsync();
        }

        private async Task LoadLatexAsync()
        {
            string cssContent = string.Empty;
            string jsContent = string.Empty;
            string autoRenderContent = string.Empty;

            try
            {
                using (var cssStream = await FileSystem.OpenAppPackageFileAsync("katex.min.css"))
                using (var reader = new StreamReader(cssStream))
                {
                    cssContent = await reader.ReadToEndAsync();
                }

                using (var jsStream = await FileSystem.OpenAppPackageFileAsync("katex.min.js"))
                using (var reader = new StreamReader(jsStream))
                {
                    jsContent = await reader.ReadToEndAsync();
                }

                using (var arStream = await FileSystem.OpenAppPackageFileAsync("auto-render.min.js"))
                using (var reader = new StreamReader(arStream))
                {
                    autoRenderContent = await reader.ReadToEndAsync();
                }
            }
            catch (Exception ex)
            {
                LatexWebView.Source = new HtmlWebViewSource
                {
                    Html = $"<html><body><p style='color:red;'>خطا در خواندن فایل‌های محلی: {ex.Message}</p></body></html>"
                };
                return;
            }

            // ۱. محاسبه ضریب اسکیل بر اساس حجم فرمول و عرض فیزیکی صفحه نمایش
            double scaleFactor = EstimateLatexScale(_latexCode);

            // بدنه HTML با استایل اصلاح شده برای حل مشکل برعکس شدن پرانتزها و اعمال اسکیل هوشمند
            string html = $@"<!DOCTYPE html>
<html lang='fa'>
<head>
    <meta charset='utf-8'>
    <meta name='viewport' content='width=device-width, initial-scale=1.0'>
    
    <style>
        {cssContent}
        
        body {{
            background-color: #112B47;
            color: #FFFFFF;
            padding: 24px;
            font-size: 18px;
            line-height: 1.7;
            margin: 0;
            font-family: system-ui, -apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, sans-serif;
            direction: rtl; /* جهت کلی صفحه برای متون فارسی راست‌به‌چپ است */
        }}
        .latex-container {{
            background-color: #1E3A5F;
            border-radius: 12px;
            padding: 20px;
            text-align: right; /* هدینگ‌ها و متون فارسی راست‌چین بمانند */
            
            /* اعمال اسکیل هوشمند روی کل کانتینر برای جلوگیری از اسکرول خوردن افقی در موبایل */
            transform: scale({scaleFactor.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture)});
            transform-origin: top right; /* مبدا اسکیل از راست بالا باشد چون متن فارسی راست‌به‌چپ است */
            width: {(100 / scaleFactor).ToString("0", System.Globalization.CultureInfo.InvariantCulture)}%; /* جبران کاهش عرض ناشی از اسکیل */
        }}
        


        /* --- رفع مشکل برعکس شدن پرانتزهای ماتریس و چپ‌به‌راست کردن فرمول‌ها --- */
        .katex-display, .katex {{
            direction: ltr !important;
            unicode-bidi: embed;
            display: inline-block;
        }}
        .katex-display {{
            display: block;
            text-align: center; /* فرمول‌های بزرگ وسط‌چین شوند */
            margin: 1em 0;
        }}
    </style>

    <script>
        {jsContent}
    </script>

    <script>
        {autoRenderContent}
    </script>

    <script>
        function renderMathAndHandleError() {{
            try {{
                if (typeof renderMathInElement === 'function') {{
                    renderMathInElement(document.body, {{
                        delimiters: [
                            {{ left: '$$', right: '$$', display: true }},
                            {{ left: '\\\\[', right: '\\\\]', display: true }},
                            {{ left: '\\\\(', right: '\\\\)', display: false }}
                        ],
                        throwOnError: false,
                        errorColor: '#FF6B6B'
                    }});
                }} else {{
                    showError('کتابخانه KaTeX به درستی تزریق نشد.');
                }}
            }} catch (e) {{
                showError(e.message);
            }}
        }}

        function showError(msg) {{
            var errDiv = document.createElement('p');
            errDiv.style.color = '#FF6B6B';
            errDiv.style.marginTop = '20px';
            errDiv.innerHTML = 'خطا در رندر فرمول‌ها.';
            if (msg) {{
                errDiv.innerHTML += '<br><small style=""color:gray;"">' + msg + '</small>';
            }}
            document.body.appendChild(errDiv);
        }}

        window.onload = function() {{
            renderMathAndHandleError();
        }};
    </script>
</head>
<body>

    <div class='latex-container'>
        {_latexCode}
    </div>

</body>
</html>";

            LatexWebView.Source = new HtmlWebViewSource { Html = html };
        }

        private async void OnCopyLatexClicked(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(_latexCode))
            {
                await Clipboard.Default.SetTextAsync(_latexCode);
                await DisplayAlert("کپی شد", "کد لاگ‌تکس کپی شد.", "باشه");
            }
        }

        // ==========================================
        // متدهای محاسبه و تنظیم اسکیل هوشمند فرمول
        // ==========================================
        private double EstimateLatexScale(string latex)
        {
            if (string.IsNullOrWhiteSpace(latex))
                return 1.0;

            double maxComplexity = 0;

            // پیدا کردن تمام بلاک‌های فرمولی ریاضی اصلی درون متن
            var matches = Regex.Matches(latex, @"\$\$(.*?)\$\$|\\\[(.*?)\\\]", RegexOptions.Singleline);

            if (matches.Count == 0)
            {
                // اگر فرمول بلاک مجزا نداشت، کل متن را بررسی می‌کنیم
                maxComplexity = CalculateBlockComplexity(latex);
            }
            else
            {
                // پیچیده‌ترین بلاک فرمول موجود را پیدا می‌کنیم تا اسکیل بر اساس بزرگ‌ترین فرمول تنظیم شود
                foreach (Match match in matches)
                {
                    double complexity = CalculateBlockComplexity(match.Value);
                    if (complexity > maxComplexity)
                    {
                        maxComplexity = complexity;
                    }
                }
            }

            // ۱. گرفتن عرض صفحه نمایش به پیکسل مستقل از تراکم (Density Independent Pixels)
            double displayWidth = DeviceDisplay.Current.MainDisplayInfo.Width / DeviceDisplay.Current.MainDisplayInfo.Density;

            // ۲. تنظیم مرز شروع اسکیل بر اساس عرض صفحه (هرچه صفحه کوچک‌تر باشد، حساسیت اسکیل بیشتر می‌شود)
            double complexityThreshold = displayWidth > 400 ? 25.0 : 18.0;

            if (maxComplexity <= complexityThreshold)
                return 1.0;

            // ۳. محاسبه ضریب اسکیل متناسب با پهنای صفحه
            double scale = 1.0 - ((maxComplexity - complexityThreshold) * 0.005);
            return Math.Max(0.55, scale); // اجازه می‌دهیم در صفحات خیلی کوچک تا ۵۵٪ هم کوچک شود
        }

        private double CalculateBlockComplexity(string formula)
        {
            double points = 0;

            // ۱. تأثیر کاراکترهای معمولی (هر کاراکتر مقداری فضا اشغال می‌کند)
            points += formula.Length * 0.15;

            // ۲. بررسی طول کلمات و متن‌های داخل فرمول (مخصوص کلمات در مبحث جایگشت و ترکیبات)
            var textMatches = Regex.Matches(formula, @"\\text\{([^}]+)\}");
            int maxTextWordLength = 0;

            foreach (Match match in textMatches)
            {
                if (match.Groups.Count > 1)
                {
                    string word = match.Groups[1].Value;
                    if (word.Length > maxTextWordLength)
                    {
                        maxTextWordLength = word.Length;
                    }
                }
            }

            // اگر کلمه طولانی (مثلاً بالای ۴ حرف مثل "computer" یا "ماتریس") در فرمول باشد، جریمه پهنا اعمال می‌شود
            if (maxTextWordLength > 4)
            {
                points += (maxTextWordLength - 4) * 4.0; // به ازای هر حرف اضافه، جریمه سنگین‌تری برای عرض در نظر می‌گیریم
            }

            // ۳. بررسی طول اعداد (پیدا کردن عدد چندرقمی با بیشترین تعداد رقم برای ماتریس‌ها)
            var numberMatches = Regex.Matches(formula, @"-?\d+(\.\d+)?");
            int maxDigitsLength = 0;
            foreach (Match match in numberMatches)
            {
                if (match.Value.Length > maxDigitsLength)
                {
                    maxDigitsLength = match.Value.Length;
                }
            }
            if (maxDigitsLength > 2)
            {
                points += (maxDigitsLength - 2) * 3.5;
            }

            // ۴. تأثیر ماتریس‌ها (بزرگ‌ترین عامل پهنای افقی)
            int ampersandCount = Regex.Matches(formula, "&").Count;
            points += ampersandCount * 8.0;

            // تعداد سطرها در محیط‌های ماتریسی (\\)
            int rowCount = Regex.Matches(formula, @"\\\\").Count;
            points += rowCount * 1.5;

            // ۵. کسرها معمولاً فشرده هستند اما ارتفاع را زیاد می‌کنند
            int fracCount = Regex.Matches(formula, @"\\frac").Count;
            points += fracCount * 3.0;

            // ۶. رادیکال‌ها و سایر دستورات عریض متداول
            int sqrtCount = Regex.Matches(formula, @"\\sqrt").Count;
            points += sqrtCount * 2.0;

            return points;
        }
    }
}