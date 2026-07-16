using MathMatrixApp.Helpers;
using MathMatrixApp.Services;
using System;
using System.Text;
using Microsoft.Maui.Controls;

namespace MathMatrixApp.ViewModels
{
    public class MultiABViewModel : BaseViewModel
    {
        private readonly MatrixService _matrixService = new MatrixService();

        // ورودی‌های ماتریس A
        private string _aRowsInput = string.Empty;
        public string ARowsInput
        {
            get => _aRowsInput;
            set => SetProperty(ref _aRowsInput, value);
        }

        private string _aColsInput = string.Empty;
        public string AColsInput
        {
            get => _aColsInput;
            set => SetProperty(ref _aColsInput, value);
        }

        private string _aMatrixInput = string.Empty;
        public string AMatrixInput
        {
            get => _aMatrixInput;
            set => SetProperty(ref _aMatrixInput, value);
        }

        // ورودی‌های ماتریس B
        private string _bColsInput = string.Empty;
        public string BColsInput
        {
            get => _bColsInput;
            set => SetProperty(ref _bColsInput, value);
        }

        private string _bMatrixInput = string.Empty;
        public string BMatrixInput
        {
            get => _bMatrixInput;
            set => SetProperty(ref _bMatrixInput, value);
        }

        // پیغام‌های وضعیت و مدیریت جریان
        private string _statusMessage = "منتظر ثبت ماتریس‌ها و اجرای محاسبات ضرب...";
        public string StatusMessage
        {
            get => _statusMessage;
            set => SetProperty(ref _statusMessage, value);
        }

        // خصوصیات داده‌های محاسباتی
        public double[,]? MatrixA { get; private set; }
        public double[,]? MatrixB { get; private set; }
        public double[,]? ResultMatrix { get; private set; }

        public Command RegisterACommand { get; }
        public Command RegisterBCommand { get; }
        public Command CalculateMultiplyCommand { get; }

        public MultiABViewModel()
        {
            RegisterACommand = new Command(RegisterMatrixA);
            RegisterBCommand = new Command(RegisterMatrixB);
            CalculateMultiplyCommand = new Command(CalculateMultiplication);
        }

        private void RegisterMatrixA()
        {
            if (string.IsNullOrWhiteSpace(ARowsInput) ||
                string.IsNullOrWhiteSpace(AColsInput) ||
                string.IsNullOrWhiteSpace(AMatrixInput))
            {
                StatusMessage = "لطفاً ابعاد و درایه‌های ماتریس A را به طور کامل وارد کنید.";
                return;
            }

            try
            {
                int rows = int.Parse(ARowsInput);
                int cols = int.Parse(AColsInput);

                MatrixA = new double[rows, cols];
                _matrixService.ParseMatrixFromString(MatrixA, AMatrixInput);

                StatusMessage = "ماتریس A با موفقیت ثبت شد. اکنون ماتریس B را تنظیم کنید.";
            }
            catch (Exception ex)
            {
                StatusMessage = $"خطا در ثبت ماتریس A: {ex.Message}";
                MatrixA = null;
            }
        }

        private void RegisterMatrixB()
        {
            if (MatrixA == null)
            {
                StatusMessage = "ابتدا باید ماتریس A را به طور کامل ثبت کنید.";
                return;
            }

            if (string.IsNullOrWhiteSpace(BColsInput) || string.IsNullOrWhiteSpace(BMatrixInput))
            {
                StatusMessage = "لطفاً ابعاد ستون و درایه‌های ماتریس B را مشخص کنید.";
                return;
            }

            try
            {
                int bCols = int.Parse(BColsInput);
                int bRows = MatrixA.GetLength(1); // تعداد سطرهای B باید برابر با ستون‌های A باشد.

                MatrixB = new double[bRows, bCols];
                _matrixService.ParseMatrixFromString(MatrixB, BMatrixInput);

                StatusMessage = "ماتریس B با موفقیت ثبت شد. دکمه محاسبه حاصل‌ضرب را لمس کنید.";
            }
            catch (Exception ex)
            {
                StatusMessage = $"خطا در ثبت ماتریس B: {ex.Message}";
                MatrixB = null;
            }
        }

        private void CalculateMultiplication()
        {
            if (MatrixA == null || MatrixB == null)
            {
                StatusMessage = "لطفاً ابتدا هر دو ماتریس A و B را ثبت کنید.";
                return;
            }

            try
            {
                ResultMatrix = _matrixService.Multiply(MatrixA, MatrixB);
                StatusMessage = "حاصل‌ضرب دو ماتریس با موفقیت محاسبه شد.";
            }
            catch (Exception ex)
            {
                StatusMessage = $"خطا در انجام محاسبات ضرب: {ex.Message}";
                ResultMatrix = null;
            }
        }

        public string GenerateLatexRepresentation()
        {
            if (MatrixA == null || MatrixB == null)
                return "<p style='color:#FF6B6B; text-align:center;'>لطفاً ابتدا هر دو ماتریس را ثبت و محاسبه کنید تا فرمول تولید شود.</p>";

            var sb = new StringBuilder();

            sb.AppendLine($"<h3>ماتریس A ({MatrixA.GetLength(0)} × {MatrixA.GetLength(1)}):</h3>");
            sb.AppendLine("$$ A = " + ConvertMatrixToLatex(MatrixA) + " $$");

            sb.AppendLine("<hr style='border-color:#1E3A5F; margin:20px 0;'>");

            sb.AppendLine($"<h3>ماتریس B ({MatrixB.GetLength(0)} × {MatrixB.GetLength(1)}):</h3>");
            sb.AppendLine("$$ B = " + ConvertMatrixToLatex(MatrixB) + " $$");

            if (ResultMatrix != null)
            {
                sb.AppendLine("<hr style='border-color:#1E3A5F; margin:20px 0;'>");
                sb.AppendLine($"<h3>حاصل‌ضرب دو ماتریس ($C = AB$):</h3>");
                sb.AppendLine("$$ C = " + ConvertMatrixToLatex(ResultMatrix) + " $$");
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
                    sb.Append(Math.Round(matrix[i, j], 4).ToString());
                    if (j < cols - 1) sb.Append(" & ");
                }
                if (i < rows - 1) sb.Append(@" \\ ");
            }
            sb.Append(@" \end{pmatrix}");
            return sb.ToString();
        }
    }
}