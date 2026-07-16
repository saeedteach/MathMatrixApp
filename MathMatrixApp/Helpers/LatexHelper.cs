// MathMatrixApp/Helpers/LatexHelper.cs
using System;
using System.Globalization;
using System.Text;

namespace MathMatrixApp.Helpers
{
    public static class LatexHelper
    {
        private static readonly CultureInfo Invariant = CultureInfo.InvariantCulture;

        /// <summary>
        /// تبدیل ماتریس به کد LaTeX (pmatrix, bmatrix, vmatrix و ...)
        /// </summary>
        public static string ToMatrixLatex(double[,] matrix, string environment = "pmatrix", int decimals = 4)
        {
            if (matrix == null || matrix.GetLength(0) == 0) return @"\text{ماتریس خالی}";

            var sb = new StringBuilder();
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            sb.Append($@"\begin{{{environment}}}");

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    double val = Math.Round(matrix[i, j], decimals);
                    sb.Append(val.ToString(Invariant));
                    if (j < cols - 1) sb.Append(" & ");
                }
                if (i < rows - 1) sb.Append(@" \\ ");
            }
            sb.Append($@"\end{{{environment}}}");
            return sb.ToString();
        }

        /// <summary>
        /// تبدیل بردار ستونی به LaTeX
        /// </summary>
        public static string ToColumnVectorLatex(double[] vector, string environment = "bmatrix", int decimals = 4)
        {
            if (vector == null || vector.Length == 0) return @"\text{بردار خالی}";

            var sb = new StringBuilder();
            sb.Append($@"\begin{{{environment}}}");
            for (int i = 0; i < vector.Length; i++)
            {
                double val = Math.Round(vector[i], decimals);
                sb.Append(val.ToString(Invariant));
                if (i < vector.Length - 1) sb.Append(@" \\ ");
            }
            sb.Append($@"\end{{{environment}}}");
            return sb.ToString();
        }

        /// <summary>
        /// ساخت ماتریس ستونی از روی ماتریس n×1
        /// </summary>
        public static string ToColumnVectorLatex(double[,] matrix, string environment = "bmatrix", int decimals = 4)
        {
            if (matrix == null) return @"\text{ماتریس خالی}";
            int n = matrix.GetLength(0);
            var vec = new double[n];
            for (int i = 0; i < n; i++) vec[i] = matrix[i, 0];
            return ToColumnVectorLatex(vec, environment, decimals);
        }

        /// <summary>
        /// ساخت بردار متغیرها (x₁, x₂, ...)
        /// </summary>
        public static string CreateVariableVector(int n, string prefix = "x")
        {
            var sb = new StringBuilder();
            sb.Append(@"\begin{bmatrix}");
            for (int i = 0; i < n; i++)
            {
                sb.Append($"{prefix}_{i + 1}");
                if (i < n - 1) sb.Append(@" \\ ");
            }
            sb.Append(@"\end{bmatrix}");
            return sb.ToString();
        }
    }
}