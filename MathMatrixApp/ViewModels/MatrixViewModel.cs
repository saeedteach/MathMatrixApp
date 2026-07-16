using MathMatrixApp.Helpers;
using MathMatrixApp.Services;
using System;
using System.Text;
using Microsoft.Maui.Controls;

namespace MathMatrixApp.ViewModels
{
    public class MatrixViewModel : BaseViewModel
    {
        private readonly MatrixService _matrixService = new MatrixService();

        // ورودی مرتبه ماتریس
        private string _nInput = string.Empty;
        public string NInput
        {
            get => _nInput;
            set => SetProperty(ref _nInput, value);
        }

        // ورودی درایه‌های ماتریس
        private string _matrixInput = string.Empty;
        public string MatrixInput
        {
            get => _matrixInput;
            set => SetProperty(ref _matrixInput, value);
        }

        // پیام وضعیت محاسبات
        private string _statusMessage = "منتظر ورود اطلاعات و محاسبه دترمینان و معکوس...";
        public string StatusMessage
        {
            get => _statusMessage;
            set => SetProperty(ref _statusMessage, value);
        }

        // خروجی‌های محاسباتی جهت فرستادن به رندرر
        public double[,]? MatrixData { get; private set; }
        public double Determinant { get; private set; }
        public double[,]? InverseMatrix { get; private set; }
        public int Size { get; private set; }

        public Command CalculateCommand { get; }

        public MatrixViewModel()
        {
            CalculateCommand = new Command(ExecuteCalculation);
        }

        private void ExecuteCalculation()
        {
            if (string.IsNullOrWhiteSpace(NInput) || string.IsNullOrWhiteSpace(MatrixInput))
            {
                StatusMessage = "لطفاً مرتبه و درایه‌های ماتریس را وارد کنید.";
                MatrixData = null;
                InverseMatrix = null;
                return;
            }

            try
            {
                int size = int.Parse(NInput.Trim());
                if (size <= 0)
                {
                    StatusMessage = "مرتبه ماتریس باید عدد مثبت باشد.";
                    MatrixData = null;
                    InverseMatrix = null;
                    return;
                }

                string input = MatrixInput.Trim();
                double[,] matrix = new double[size, size];
                _matrixService.ParseMatrixFromString(matrix, input);

                Size = size;
                MatrixData = matrix;
                Determinant = _matrixService.GetDeterminant(matrix);

                if (Math.Abs(Determinant) > 1e-10)
                {
                    InverseMatrix = _matrixService.GetInverse(matrix);
                }
                else
                {
                    InverseMatrix = null;
                }

                StatusMessage = "محاسبات با موفقیت انجام شد. کلید نمایش بصری را لمس کنید.";
            }
            catch (Exception ex)
            {
                StatusMessage = $"خطا در انجام محاسبات: {ex.Message}";
                MatrixData = null;
                InverseMatrix = null;
            }
        }

        /// <summary>
        /// تولید فرمول‌های نهایی LaTeX جهت ارسال به رندرر مرکزی
        /// </summary>
        public string GenerateLatexRepresentation()
        {
            if (MatrixData == null)
                return "<p style='color:#FF6B6B; text-align:center;'>ابتدا محاسبات را با موفقیت انجام دهید.</p>";

            var sb = new StringBuilder();

            // ماتریس ورودی
            string matrixLatex = MatrixToLatex(MatrixData);
            sb.AppendLine("<h3>ماتریس ورودی A:</h3>");
            sb.AppendLine($"$$ A = {matrixLatex} $$");
            sb.AppendLine("<hr style='border-color:#2A4B7C; margin:20px 0;'>");

            // دترمینان
            sb.AppendLine("<h3>دترمینان ماتریس:</h3>");
            sb.AppendLine($"$$ \\det(A) = {Determinant:F6} $$");
            sb.AppendLine("<hr style='border-color:#2A4B7C; margin:20px 0;'>");

            // ماتریس معکوس
            sb.AppendLine("<h3>ماتریس معکوس:</h3>");
            if (InverseMatrix != null)
            {
                string inverseLatex = MatrixToLatex(InverseMatrix);
                sb.AppendLine($"$$ A^{{-1}} = {inverseLatex} $$");
            }
            else
            {
                sb.AppendLine("<p style='color:#FF6B6B; text-align:center; font-size:16px;'>ماتریس معکوس‌پذیر نیست (دترمینان صفر است).</p>");
            }

            return sb.ToString();
        }

        /// <summary>
        /// تبدیل آرایه دوبعدی به فرمول LaTeX ماتریس
        /// </summary>
        private string MatrixToLatex(double[,] matrix)
        {
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            var sb = new StringBuilder("\\begin{pmatrix} ");
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    // نمایش با حداکثر ۴ رقم اعشار معنادار
                    sb.Append(matrix[i, j].ToString("G6"));
                    if (j < cols - 1)
                        sb.Append(" & ");
                }
                if (i < rows - 1)
                    sb.Append(" \\\\ ");
            }
            sb.Append(" \\end{pmatrix}");
            return sb.ToString();
        }
    }
}