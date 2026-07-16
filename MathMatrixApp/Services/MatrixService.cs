// Services/MatrixService.cs
using System;
using System.Text;

namespace MathMatrixApp.Services;

public class MatrixService
{
    // ==================== ضرب ماتریس ====================
    public double[,] Multiply(double[,] a, double[,] b)
    {
        int rowsA = a.GetLength(0);
        int colsA = a.GetLength(1);
        int colsB = b.GetLength(1);

        double[,] result = new double[rowsA, colsB];

        for (int i = 0; i < rowsA; i++)
            for (int j = 0; j < colsB; j++)
                for (int k = 0; k < colsA; k++)
                    result[i, j] += a[i, k] * b[k, j];

        return result;
    }

    // ==================== دترمینان ماتریس ====================
    public double GetDeterminant(double[,] matrix)
    {
        int n = matrix.GetLength(0);

        if (n == 1)
            return matrix[0, 0];

        if (n == 2)
            return matrix[0, 0] * matrix[1, 1] - matrix[0, 1] * matrix[1, 0];

        double det = 0;

        for (int j = 0; j < n; j++)
        {
            double[,] minor = GetMinor(matrix, 0, j);
            double sign = (j % 2 == 0) ? 1 : -1;
            det += sign * matrix[0, j] * GetDeterminant(minor);
        }

        return det;
    }

    // ==================== ماتریس همساز (Adjugate) ====================
    public double[,] GetAdjugate(double[,] matrix)
    {
        int n = matrix.GetLength(0);
        double[,] adjugate = new double[n, n];

        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < n; j++)
            {
                double det = GetDeterminant(GetMinor(matrix, i, j));
                adjugate[i, j] = Math.Pow(-1, i + j) * det;
            }
        }

        return adjugate;
    }

    // ==================== معکوس ماتریس ====================
    public double[,] GetInverse(double[,] matrix)
    {
        double det = GetDeterminant(matrix);

        if (Math.Abs(det) < 1e-10)
            return new double[matrix.GetLength(0), matrix.GetLength(1)]; // ماتریس صفر

        double[,] adjugate = GetAdjugate(matrix);
        int n = matrix.GetLength(0);
        double[,] inverse = new double[n, n];

        for (int i = 0; i < n; i++)
            for (int j = 0; j < n; j++)
                inverse[i, j] = adjugate[j, i] / det;

        return inverse;
    }

    // ==================== استخراج ماتریس فرعی ====================
    private double[,] GetMinor(double[,] matrix, int rowToRemove, int colToRemove)
    {
        int n = matrix.GetLength(0);
        double[,] minor = new double[n - 1, n - 1];

        int r = 0, c = 0;

        for (int i = 0; i < n; i++)
        {
            if (i == rowToRemove) continue;

            c = 0;
            for (int j = 0; j < n; j++)
            {
                if (j == colToRemove) continue;
                minor[r, c] = matrix[i, j];
                c++;
            }
            r++;
        }

        return minor;
    }

    // ==================== پارس کردن ماتریس از رشته ====================
    public double[,] ParseMatrixFromString(double[,] matrix, string input)
    {
        if (string.IsNullOrWhiteSpace(input))
            throw new ArgumentException("رشته ورودی نمی‌تواند خالی باشد.");

        string[] values = input.Split(',', StringSplitOptions.RemoveEmptyEntries);
        int rows = matrix.GetLength(0);
        int cols = matrix.GetLength(1);

        if (values.Length != rows * cols)
            throw new ArgumentException("تعداد اعداد با ابعاد ماتریس مطابقت ندارد.");

        int index = 0;
        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++)
            {
                if (double.TryParse(values[index++].Trim(), out double value))
                    matrix[i, j] = value;
                else
                    throw new FormatException($"مقدار '{values[index - 1]}' عدد معتبری نیست.");
            }
        }

        return matrix;
    }

    // ==================== چاپ ماتریس ====================
    public string PrintMatrix(double[,] matrix)
    {
        if (matrix == null || matrix.Length == 0)
            return "ماتریس خالی است.";

        var sb = new StringBuilder();
        int rows = matrix.GetLength(0);
        int cols = matrix.GetLength(1);

        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++)
            {
                string value = Math.Round(matrix[i, j], 3).ToString("F3");
                sb.AppendFormat("{0,8}\t", value);
            }
            sb.AppendLine();
        }

        return sb.ToString();
    }

    // ==================== چاپ دستگاه معادلات خطی ====================
    public string PrintLinearSystem(double[,] coefficients, double[] constants)
    {
        if (coefficients == null || constants == null)
            return "ورودی نامعتبر است.";

        var sb = new StringBuilder();
        int rows = coefficients.GetLength(0);
        int cols = coefficients.GetLength(1);

        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++)
            {
                double coeff = Math.Round(coefficients[i, j], 3);
                string sign = (j == 0) ? "" : (coeff >= 0 ? " + " : " - ");

                if (j == 0)
                    sb.Append($"{coeff:F3}x{j}");
                else
                    sb.Append($"{sign}{Math.Abs(coeff):F3}x{j}");
            }
            sb.AppendLine($" = {Math.Round(constants[i], 3):F3}");
        }

        return sb.ToString();
    }

    // ==================== تولید کد لاگ‌تکس ====================
    public string GenerateLatexMatrix(double[,] matrix)
    {
        if (matrix == null) return string.Empty;

        var sb = new StringBuilder();
        sb.AppendLine(@"\begin{pmatrix}");

        int rows = matrix.GetLength(0);
        int cols = matrix.GetLength(1);

        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++)
            {
                sb.Append(Math.Round(matrix[i, j], 3).ToString("F3"));
                if (j < cols - 1)
                    sb.Append(" & ");
            }
            sb.AppendLine(@" \\");
        }

        sb.Append(@"\end{pmatrix}");
        return sb.ToString();
    }
}