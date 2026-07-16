using MathMatrixApp.Helpers;
using MathMatrixApp.Services;
using Microsoft.Maui.Controls;
using System;
using System.Text;

namespace MathMatrixApp.ViewModels
{
    public class LinearSystemViewModel : BaseViewModel
    {
        private readonly MatrixService _matrixService = new MatrixService();

        // استفاده از ? یا مقداردهی اولیه برای رفع خطاهای Non-nullable هنگام بیلد
        private string _nInput = string.Empty;
        public string NInput
        {
            get => _nInput;
            set => SetProperty(ref _nInput, value);
        }

        private string _aInput = string.Empty;
        public string AInput
        {
            get => _aInput;
            set => SetProperty(ref _aInput, value);
        }

        private string _cInput = string.Empty;
        public string CInput
        {
            get => _cInput;
            set => SetProperty(ref _cInput, value);
        }

        private string _equationsText = string.Empty;
        public string EquationsText
        {
            get => _equationsText;
            set => SetProperty(ref _equationsText, value);
        }

        private string _solutionText = string.Empty;
        public string SolutionText
        {
            get => _solutionText;
            set => SetProperty(ref _solutionText, value);
        }

        // استفاده از علامت سوال (?) برای متغیرهای nullable جهت رفع خطاها
        public double[,]? MatrixA { get; private set; }
        public double[,]? MatrixC { get; private set; }
        public double[,]? SolutionMatrix { get; private set; }

        public Command CalculateCommand { get; }

        public LinearSystemViewModel()
        {
            CalculateCommand = new Command(Calculate);
        }

        public void Calculate()
        {
            if (string.IsNullOrWhiteSpace(NInput) ||
                string.IsNullOrWhiteSpace(AInput) ||
                string.IsNullOrWhiteSpace(CInput))
            {
                SolutionText = "لطفاً تمام فیلدها را پر کنید.";
                return;
            }

            try
            {
                int n = int.Parse(NInput);
                double[,] A = new double[n, n];
                double[,] C = new double[n, 1];

                _matrixService.ParseMatrixFromString(A, AInput);
                _matrixService.ParseMatrixFromString(C, CInput);

                MatrixA = A;
                MatrixC = C;

                EquationsText = _matrixService.PrintLinearSystem(A, GetVector(C));

                double det = _matrixService.GetDeterminant(A);

                if (Math.Abs(det) < 1e-10)
                {
                    SolutionText = "دستگاه جواب یکتا ندارد (دترمینان صفر است).";
                    SolutionMatrix = null;
                    return;
                }

                double[,] inverse = _matrixService.GetInverse(A);
                double[,] X = _matrixService.Multiply(inverse, C);

                SolutionMatrix = X;
                SolutionText = _matrixService.PrintMatrix(X);
            }
            catch (Exception ex)
            {
                SolutionText = $"خطا: {ex.Message}";
                SolutionMatrix = null;
                MatrixA = null;
                MatrixC = null;
            }
        }

        // تبدیل متد به static برای رفع هشدار کارایی و کدنویسی تمیزتر
        private static double[] GetVector(double[,] matrix)
        {
            int rows = matrix.GetLength(0);
            double[] vector = new double[rows];
            for (int i = 0; i < rows; i++)
                vector[i] = matrix[i, 0];
            return vector;
        }

        public string GenerateLatexRepresentation()
        {
            if (MatrixA == null || MatrixC == null)
            {
                return "لطفاً ابتدا محاسبات را با موفقیت انجام دهید تا فرمول ریاضی تولید شود.";
            }

            var sb = new StringBuilder();
            int n = MatrixA.GetLength(0);

            sb.AppendLine("<h3>دستگاه معادلات به فرم ماتریسی ( $AX = C$ ):</h3>");
            sb.AppendLine("$$");

            sb.Append(@"\begin{pmatrix}");
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    sb.Append(Math.Round(MatrixA[i, j], 4));
                    if (j < n - 1) sb.Append(" & ");
                }
                if (i < n - 1) sb.Append(@" \\ ");
            }
            sb.Append(@"\end{pmatrix}");

            sb.Append(@"\begin{pmatrix}");
            for (int i = 0; i < n; i++)
            {
                sb.Append($"x_{i + 1}");
                if (i < n - 1) sb.Append(@" \\ ");
            }
            sb.Append(@"\end{pmatrix}");

            sb.Append(" = ");

            sb.Append(@"\begin{pmatrix}");
            for (int i = 0; i < n; i++)
            {
                sb.Append(Math.Round(MatrixC[i, 0], 4));
                if (i < n - 1) sb.Append(@" \\ ");
            }
            sb.Append(@"\end{pmatrix}");
            sb.AppendLine("$$");

            sb.AppendLine("<hr style='border-color: #1E3A5F; margin: 20px 0;'>");

            if (SolutionMatrix != null)
            {
                sb.AppendLine("<h3>بردار مجهولات محاسبه شده ( $X$ ):</h3>");
                sb.AppendLine("$$ X = ");
                sb.Append(@"\begin{bmatrix}");
                for (int i = 0; i < n; i++)
                {
                    sb.Append(Math.Round(SolutionMatrix[i, 0], 4));
                    if (i < n - 1) sb.Append(@" \\ ");
                }
                sb.Append(@"\end{bmatrix}");
                sb.AppendLine("$$");
            }
            else
            {
                sb.AppendLine("<p style='color: #FF6B6B;'>این دستگاه فاقد جواب یکتا است یا دترمینان آن صفر می‌باشد.</p>");
            }

            return sb.ToString();
        }

       
    }
}