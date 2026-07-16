using MathMatrixApp.Helpers;
using MathMatrixApp.Services;
using System;
using System.Globalization; // اضافه شده برای حل مشکل اعشار
using System.Text;
using Microsoft.Maui.Controls;

namespace MathMatrixApp.ViewModels
{
    public class PowerViewModel : BaseViewModel
    {
        private readonly MatrixService _matrixService = new MatrixService();

        // ورودی‌ها
        private string _sizeInput = string.Empty;
        public string SizeInput
        {
            get => _sizeInput;
            set => SetProperty(ref _sizeInput, value);
        }

        private string _matrixInput = string.Empty;
        public string MatrixInput
        {
            get => _matrixInput;
            set => SetProperty(ref _matrixInput, value);
        }

        private string _powerInput = string.Empty;
        public string PowerInput
        {
            get => _powerInput;
            set => SetProperty(ref _powerInput, value);
        }

        private string _statusMessage = "منتظر ورود اطلاعات و ثبت ماتریس...";
        public string StatusMessage
        {
            get => _statusMessage;
            set => SetProperty(ref _statusMessage, value);
        }

        // استفاده از فیلد پشتیبان و SetProperty جهت اطلاع‌رسانی به UI (استاندارد MVVM)
        private double[,]? _matrixA;
        public double[,]? MatrixA
        {
            get => _matrixA;
            private set => SetProperty(ref _matrixA, value);
        }

        private double[,]? _resultMatrix;
        public double[,]? ResultMatrix
        {
            get => _resultMatrix;
            private set => SetProperty(ref _resultMatrix, value);
        }

        private int _calculatedPower;
        public int CalculatedPower
        {
            get => _calculatedPower;
            private set => SetProperty(ref _calculatedPower, value);
        }

        public Command CalculatePowerCommand { get; }

        public PowerViewModel()
        {
            CalculatePowerCommand = new Command(CalculatePower);
        }

        private void CalculatePower()
        {
            if (string.IsNullOrWhiteSpace(SizeInput) ||
                string.IsNullOrWhiteSpace(MatrixInput) ||
                string.IsNullOrWhiteSpace(PowerInput))
            {
                StatusMessage = "لطفاً تمام فیلدها را پر کنید.";
                return;
            }

            try
            {
                int n = int.Parse(SizeInput);
                int power = int.Parse(PowerInput);

                if (power < 0)
                {
                    StatusMessage = "توان نمی‌تواند منفی باشد.";
                    return;
                }

                MatrixA = new double[n, n];
                _matrixService.ParseMatrixFromString(MatrixA, MatrixInput);

                // محاسبه توان ماتریس
                var tempResult = new double[n, n];
                for (int i = 0; i < n; i++)
                    tempResult[i, i] = 1; // ماتریس همانی (Identity)

                for (int i = 0; i < power; i++)
                {
                    tempResult = _matrixService.Multiply(tempResult, MatrixA);
                }

                ResultMatrix = tempResult;
                CalculatedPower = power;
                StatusMessage = $"توان {power} ماتریس با موفقیت محاسبه شد.";
            }
            catch (Exception ex)
            {
                StatusMessage = $"خطا: {ex.Message}";
                MatrixA = null;
                ResultMatrix = null;
                CalculatedPower = 0; // رفع باگ ۲: بازنشانی متغیر توان در زمان خطا
            }
        }

        public string GenerateLatexRepresentation()
        {
            if (MatrixA == null)
                return "<p style='color:#FF6B6B; text-align:center;'>ابتدا ماتریس را محاسبه کنید تا فرمول ریاضی تولید شود.</p>";

            var sb = new StringBuilder();

            sb.AppendLine("<h3>ماتریس پایه A:</h3>");
            sb.AppendLine("$$ A = " + ConvertMatrixToLatex(MatrixA) + " $$");

            if (ResultMatrix != null && CalculatedPower >= 0)
            {
                sb.AppendLine("<hr style='border-color:#1E3A5F; margin:20px 0;'>");
                sb.AppendLine($"<h3>ماتریس به توان {CalculatedPower} ($A^{{{CalculatedPower}}}$):</h3>");
                sb.AppendLine("$$ A^{" + CalculatedPower + "} = " + ConvertMatrixToLatex(ResultMatrix) + " $$");
            }

            return sb.ToString();
        }

        private string ConvertMatrixToLatex(double[,] matrix)
        {
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            var sb = new StringBuilder();

            sb.Append(@"\begin{pmatrix} ");
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    // رفع باگ ۱: استفاده از InvariantCulture برای تضمین رندر صحیح ممیز اعشاری (.)
                    double roundedValue = Math.Round(matrix[i, j], 4);
                    sb.Append(roundedValue.ToString(CultureInfo.InvariantCulture));

                    if (j < cols - 1) sb.Append(" & ");
                }
                if (i < rows - 1) sb.Append(@" \\ ");
            }
            sb.Append(@" \end{pmatrix}");
            return sb.ToString();
        }
    }
}