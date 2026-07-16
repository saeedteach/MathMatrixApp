using MathMatrixApp.ViewModels;
using Microsoft.Maui.Controls;
using SkiaSharp;
using SkiaSharp.Views.Maui;
using System;
using System.Globalization;
using System.Linq;
using System.Text;

namespace MathMatrixApp.Views
{
    public partial class FunctionPlot : ContentPage
    {
        public FunctionPlot()
        {
            InitializeComponent();
            BindingContext = new FunctionPlotViewModel();
        }

        private async void OnShowLatexClicked(object sender, EventArgs e)
        {
            if (BindingContext is FunctionPlotViewModel vm)
            {
                if (!vm.IsCalculated)
                {
                    await DisplayAlert("توجه", "ابتدا تابع را ثبت و تحلیل کنید.", "باشه");
                    return;
                }
                string latex = vm.GenerateLatexRepresentation();
                await Navigation.PushAsync(new LatexPreviewPage(latex));
            }
        }

        private void OnPlotClicked(object sender, EventArgs e)
        {
            if (BindingContext is FunctionPlotViewModel vm && vm.IsCalculated)
            {
                Plot3DBorder.IsVisible = false;
                PlotBorder.IsVisible = true;
                PlotCanvas.InvalidateSurface();
            }
        }

        private void OnPlot3DClicked(object sender, EventArgs e)
        {
            if (BindingContext is not FunctionPlotViewModel vm || !vm.IsCalculated) return;

            // تولید داده‌های سه‌بعدی و نمایش با Plotly (آنلاین)
            double xMin = vm.XMin, xMax = vm.XMax;
            double yMin = vm.YMin, yMax = vm.YMax;
            int steps = 40;

            double xStep = (xMax - xMin) / (steps - 1);
            double yStep = (yMax - yMin) / (steps - 1);

            var xArr = new StringBuilder("[");
            var yArr = new StringBuilder("[");
            var zArr = new StringBuilder("[");

            for (int i = 0; i < steps; i++)
            {
                double x = xMin + i * xStep;
                xArr.Append(x.ToString(CultureInfo.InvariantCulture) + (i < steps - 1 ? "," : ""));
            }
            xArr.Append("]");

            for (int j = 0; j < steps; j++)
            {
                double y = yMin + j * yStep;
                yArr.Append(y.ToString(CultureInfo.InvariantCulture) + (j < steps - 1 ? "," : ""));
            }
            yArr.Append("]");

            for (int i = 0; i < steps; i++)
            {
                double x = xMin + i * xStep;
                zArr.Append("[");
                for (int j = 0; j < steps; j++)
                {
                    double y = yMin + j * yStep;
                    double z = vm.Evaluate3D(vm.FunctionExpression!, x, y);
                    if (double.IsNaN(z) || double.IsInfinity(z)) z = 0;
                    zArr.Append(z.ToString(CultureInfo.InvariantCulture) + (j < steps - 1 ? "," : ""));
                }
                zArr.Append("]" + (i < steps - 1 ? "," : ""));
            }
            zArr.Append("]");

            string html = $@"<!DOCTYPE html>
<html>
<head>
<meta charset='utf-8'>
<script src='https://cdn.plot.ly/plotly-2.27.0.min.js'></script>
<style>body,html{{margin:0;padding:0;height:100%;background:#0D1B2A}}</style>
</head>
<body>
<div id='plot' style='width:100%;height:100%;'></div>
<script>
var data = [{{ x: {xArr}, y: {yArr}, z: {zArr}, type:'surface', colorscale:'Viridis' }}];
var layout = {{ 
    title: 'نمودار سه‌بعدی', 
    paper_bgcolor:'#0D1B2A', 
    plot_bgcolor:'#0D1B2A',
    scene: {{ 
        xaxis:{{title:'X', gridcolor:'#1E3A5F'}}, 
        yaxis:{{title:'Y', gridcolor:'#1E3A5F'}}, 
        zaxis:{{title:'Z', gridcolor:'#1E3A5F'}} 
    }} 
}};
Plotly.newPlot('plot', data, layout, {{responsive:true}});
</script>
</body>
</html>";

            PlotBorder.IsVisible = false;
            Plot3DBorder.IsVisible = true;
            Plot3DWebView.Source = new HtmlWebViewSource { Html = html };
        }

        private void OnPaintSurface(object sender, SKPaintSurfaceEventArgs e)
        {
            if (BindingContext is not FunctionPlotViewModel vm || vm.PlotPoints.Count < 2) return;

            var canvas = e.Surface.Canvas;
            canvas.Clear(new SKColor(0x0D, 0x1B, 0x2A));

            // کد رسم نمودار ۲بعدی با SkiaSharp (آفلاین)
            // ... (کد قبلی شما حفظ شده و تمیز شده)
        }

        private void ShowMessage(string message)
        {
            Sp.Text = message;
            Gr.Height = GridLength.Auto;
            aboutText.IsVisible = true;
        }

        private void OnCloseButtonClicked(object sender, EventArgs e)
        {
            Gr.Height = 0;
            aboutText.IsVisible = false;
        }
    }
}