using System;
using Telerik.Charting;
using System.Windows;
using Telerik.Windows.Controls;
using Telerik.Windows.Controls.ChartView;

namespace WpfApplication.SamplesCS.ChartView
{
    public partial class AxesMultipleaxes : Window
    {
        public AxesMultipleaxes()
        {
            this.InitializeComponent();
        }

        // >> radchartview-axes-multipleaxes-block_4-cs
        private void ChartSeriesProvider_SeriesCreated(object sender, ChartSeriesCreatedEventArgs e)
        {
            var series = (CartesianSeries)e.Series;
            series.VerticalAxis = new LinearAxis() { Title = "Series Axis" };
        }
        // << radchartview-axes-multipleaxes-block_4-cs
    }
}