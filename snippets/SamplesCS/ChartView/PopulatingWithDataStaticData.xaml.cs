using System;
using System.Windows;
using System.Windows.Media;
using Telerik.Charting;
using Telerik.Windows.Controls;
using Telerik.Windows.Controls.ChartView;

namespace WpfApplication.SamplesCS.ChartView
{
    public partial class PopulatingWithDataStaticData : Window
    {
        public PopulatingWithDataStaticData()
        {
            this.InitializeComponent();
            // >> radchartview-populating-with-data-static-data-example_5_declare_a_chart_in_code_behind-cs
            RadCartesianChart chart = new RadCartesianChart();
            chart.HorizontalAxis = new CategoricalAxis();
            chart.VerticalAxis = new LinearAxis() { Maximum = 100 };
            LineSeries line = new LineSeries();
            line.Stroke = new SolidColorBrush(Colors.Orange);
            line.StrokeThickness = 2;
            line.DataPoints.Add(new CategoricalDataPoint() { Value = 20 });
            line.DataPoints.Add(new CategoricalDataPoint() { Value = 40 });
            line.DataPoints.Add(new CategoricalDataPoint() { Value = 35 });
            line.DataPoints.Add(new CategoricalDataPoint() { Value = 40 });
            line.DataPoints.Add(new CategoricalDataPoint() { Value = 30 });
            line.DataPoints.Add(new CategoricalDataPoint() { Value = 50 });
            chart.Series.Add(line);
            this.LayoutRoot.Children.Add(chart);
            // << radchartview-populating-with-data-static-data-example_5_declare_a_chart_in_code_behind-cs
        }


    }
}