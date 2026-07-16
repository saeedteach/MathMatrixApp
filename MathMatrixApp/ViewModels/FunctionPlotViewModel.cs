using NCalc;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using Microsoft.Maui.Controls;

namespace MathMatrixApp.ViewModels
{
    public class FunctionPlotViewModel : BaseViewModel
    {
        private string _functionInput = string.Empty;
        public string FunctionInput { get => _functionInput; set => SetProperty(ref _functionInput, value); }

        private string _xMinInput = string.Empty;
        public string XMinInput { get => _xMinInput; set => SetProperty(ref _xMinInput, value); }

        private string _xMaxInput = string.Empty;
        public string XMaxInput { get => _xMaxInput; set => SetProperty(ref _xMaxInput, value); }

        private string _yMinInput = string.Empty;
        public string YMinInput { get => _yMinInput; set => SetProperty(ref _yMinInput, value); }

        private string _yMaxInput = string.Empty;
        public string YMaxInput { get => _yMaxInput; set => SetProperty(ref _yMaxInput, value); }

        private string _statusMessage = "منتظر ورود تابع و دامنه‌ها...";
        public string StatusMessage { get => _statusMessage; set => SetProperty(ref _statusMessage, value); }

        private string _extremaMessage = string.Empty;
        public string ExtremaMessage { get => _extremaMessage; set => SetProperty(ref _extremaMessage, value); }

        public string? FunctionExpression { get; private set; }
        public double XMin { get; private set; }
        public double XMax { get; private set; }
        public double YMin { get; private set; }
        public double YMax { get; private set; }
        public bool IsCalculated { get; private set; }
        public List<(double X, double Y)> PlotPoints { get; private set; } = new();

        public Command CalculateCommand { get; }

        public FunctionPlotViewModel()
        {
            CalculateCommand = new Command(ExecuteCalculation);
        }

        private void ExecuteCalculation()
        {
            if (string.IsNullOrWhiteSpace(FunctionInput) ||
                string.IsNullOrWhiteSpace(XMinInput) ||
                string.IsNullOrWhiteSpace(XMaxInput))
            {
                StatusMessage = "لطفاً فرمول تابع و دامنه X را وارد کنید.";
                IsCalculated = false;
                PlotPoints.Clear();
                ExtremaMessage = string.Empty;
                return;
            }

            try
            {
                string expr = AutoInsertMultiplyOperators(FunctionInput.Trim());

                double xmin = double.Parse(XMinInput.Trim(), CultureInfo.InvariantCulture);
                double xmax = double.Parse(XMaxInput.Trim(), CultureInfo.InvariantCulture);

                double ymin = string.IsNullOrWhiteSpace(YMinInput) ? xmin : double.Parse(YMinInput.Trim(), CultureInfo.InvariantCulture);
                double ymax = string.IsNullOrWhiteSpace(YMaxInput) ? xmax : double.Parse(YMaxInput.Trim(), CultureInfo.InvariantCulture);

                if (xmin >= xmax || ymin >= ymax)
                {
                    StatusMessage = "خطا: حداقل باید از حداکثر کوچکتر باشد.";
                    IsCalculated = false;
                    return;
                }

                FunctionExpression = expr;
                XMin = xmin;
                XMax = xmax;
                YMin = ymin;
                YMax = ymax;

                PlotPoints = GeneratePlotPoints(expr, xmin, xmax, 600);

                if (PlotPoints.Count < 2)
                {
                    StatusMessage = "نقاط معتبری تولید نشد.";
                    IsCalculated = false;
                    return;
                }

                var minPoint = PlotPoints.OrderBy(p => p.Y).First();
                var maxPoint = PlotPoints.OrderByDescending(p => p.Y).First();

                ExtremaMessage = $"مینیمم: f({minPoint.X:G4}) = {minPoint.Y:G4}\n" +
                                 $"ماکسیمم: f({maxPoint.X:G4}) = {maxPoint.Y:G4}";

                IsCalculated = true;
                StatusMessage = "محاسبات با موفقیت انجام شد.";
            }
            catch (Exception ex)
            {
                StatusMessage = $"خطا: {ex.Message}";
                IsCalculated = false;
                PlotPoints.Clear();
            }
        }

        private List<(double X, double Y)> GeneratePlotPoints(string expression, double xmin, double xmax, int count)
        {
            var points = new List<(double X, double Y)>();
            double step = (xmax - xmin) / (count - 1);

            for (int i = 0; i < count; i++)
            {
                double x = xmin + i * step;
                double y = Evaluate2D(expression, x);
                if (!double.IsNaN(y) && !double.IsInfinity(y))
                    points.Add((x, y));
            }
            return points;
        }

        public double Evaluate2D(string expression, double xValue)
        {
            try
            {
                var e = new NCalc.Expression(PrepareExpression(expression));
                e.Parameters["x"] = xValue;
                e.Parameters["y"] = 0;
                return Convert.ToDouble(e.Evaluate(), CultureInfo.InvariantCulture);
            }
            catch { return double.NaN; }
        }

        public double Evaluate3D(string expression, double xVal, double yVal)
        {
            try
            {
                var e = new NCalc.Expression(PrepareExpression(expression));
                e.Parameters["x"] = xVal;
                e.Parameters["y"] = yVal;
                return Convert.ToDouble(e.Evaluate(), CultureInfo.InvariantCulture);
            }
            catch { return double.NaN; }
        }

        private static string PrepareExpression(string expr)
        {
            return expr.ToLower()
                       .Replace(" ", "")
                       .Replace("π", "pi")
                       .Replace("pi", Math.PI.ToString(CultureInfo.InvariantCulture))
                       .Replace("e", Math.E.ToString(CultureInfo.InvariantCulture));
        }

        private static string AutoInsertMultiplyOperators(string expr)
        {
            if (string.IsNullOrWhiteSpace(expr)) return expr;
            string f = expr;
            f = Regex.Replace(f, @"(\d)([a-zA-Z\(])", "$1*$2");
            f = Regex.Replace(f, @"([a-zA-Z])(\()", "$1*$2");
            f = Regex.Replace(f, @"(\))(\()", "$1*$2");
            f = Regex.Replace(f, @"(\))([a-zA-Z\d])", "$1*$2");
            return f;
        }

        public string GenerateLatexRepresentation()
        {
            if (!IsCalculated || string.IsNullOrEmpty(FunctionExpression))
                return "<p style='color:red; text-align:center;'>ابتدا محاسبات را انجام دهید.</p>";

            string latex = ConvertToLatex(FunctionExpression);
            return $"<h3>تابع:</h3>$$ f(x) = {latex} $$<hr><h3>دامنه X:</h3>$$ x \\in [{XMin:G4}, {XMax:G4}] $$";
        }

        private static string ConvertToLatex(string expr)
        {
            string result = expr.Replace(" ", "").Replace("*", " \\times ")
                                .Replace("pi", "\\pi").Replace("sin", "\\sin")
                                .Replace("cos", "\\cos").Replace("tan", "\\tan")
                                .Replace("sqrt", "\\sqrt").Replace("abs", "\\lvert")
                                .Replace("log", "\\log").Replace("exp", "\\exp");

            result = Regex.Replace(result, @"\^(\w+)", "^{$1}");
            result = Regex.Replace(result, @"\^\(([^)]+)\)", "^{($1)}");
            return result;
        }
    }
}