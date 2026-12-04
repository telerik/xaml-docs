using System;
using System.Windows;
using System.Windows.Media;
using Telerik.Charting;
using Telerik.Windows.Controls;
using Telerik.Windows.Controls.ChartView;

namespace WpfApplication.SamplesCS.ChartView
{
    public partial class FeaturesAnnotationsGettingStarted : Window
    {
        RadPolarChart polarChart;
        public FeaturesAnnotationsGettingStarted()
        {
            this.InitializeComponent();
            // >> radchartview-features-annotations-getting-started-block_2-cs
            cartesianChart.Annotations.Add(
                new CartesianGridLineAnnotation
                {
                    Axis = cartesianChart.VerticalAxis,
                    Value = 6,
                    Stroke = new SolidColorBrush(Colors.Red),
                    StrokeThickness = 1
                });
            cartesianChart.Annotations.Add(
                new CartesianGridLineAnnotation
                {
                    Axis = cartesianChart.HorizontalAxis,
                    Value = 2.8,
                    Stroke = new SolidColorBrush(Colors.Blue),
                    StrokeThickness = 1
                });
            // << radchartview-features-annotations-getting-started-block_2-cs

            // >> radchartview-features-annotations-getting-started-block_4-cs
            polarChart.Annotations.Add(
                new PolarAxisGridLineAnnotation { Value = 2, Stroke = new SolidColorBrush(Colors.Red) });
            polarChart.Annotations.Add(
                new PolarAxisGridLineAnnotation { Value = 7, Stroke = new SolidColorBrush(Colors.LightGreen) });
            polarChart.Annotations.Add(
                new PolarAxisGridLineAnnotation { Value = 8, Stroke = new SolidColorBrush(Colors.LightBlue) });
            // << radchartview-features-annotations-getting-started-block_4-cs
        }


    }
}