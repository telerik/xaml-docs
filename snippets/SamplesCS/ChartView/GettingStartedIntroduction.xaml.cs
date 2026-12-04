using System;
using System.Windows;
using System.Windows.Controls;

// >> radchartview-getting-started-introduction-example_5_required_usings_for_the_chartview_components-cs
using Telerik.Charting;
using Telerik.Windows.Controls;
using Telerik.Windows.Controls.ChartView;
// << radchartview-getting-started-introduction-example_5_required_usings_for_the_chartview_components-cs

namespace WpfApplication.SamplesCS.ChartView
{
    public partial class GettingStartedIntroduction : Window
    {
        Grid LayoutRoot;
        public GettingStartedIntroduction()
        {
            this.InitializeComponent();
            // >> radchartview-getting-started-introduction-example_4_sample_chart_definition_in_code-cs
            RadCartesianChart chart = new RadCartesianChart();
            CategoricalAxis catAxis = new CategoricalAxis();
            LinearAxis lineAxis = new LinearAxis();
            chart.HorizontalAxis = catAxis;
            chart.VerticalAxis = lineAxis;

            BarSeries barSeries = new BarSeries();
            barSeries.DataPoints.Add(new CategoricalDataPoint() { Category = "Apples", Value = 20 });
            barSeries.DataPoints.Add(new CategoricalDataPoint() { Category = "Bananas", Value = 28 });
            barSeries.DataPoints.Add(new CategoricalDataPoint() { Category = "Oranges", Value = 17 });
            barSeries.DataPoints.Add(new CategoricalDataPoint() { Category = "Strawberries", Value = 30 });
            chart.Series.Add(barSeries);

            this.LayoutRoot.Children.Add(chart);
            // << radchartview-getting-started-introduction-example_4_sample_chart_definition_in_code-cs
        }
    }
}