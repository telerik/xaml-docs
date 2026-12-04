using System;
using Telerik.Charting;
using System.Windows;
using System.Collections.ObjectModel;
using Telerik.Windows.Controls;
using Telerik.Windows.Controls.ChartView;

namespace WpfApplication.SamplesCS.ChartView
{
    public partial class EmptyDataPoints : Window
    {
        LineSeries lineSeries;
        ScatterLineSeries scatterLineSeries;
        public EmptyDataPoints()
        {
            this.InitializeComponent();
            // >> radchartview-empty-data-points-creating_an_empty_data_point_in_code-cs
            this.lineSeries.DataPoints.Add(new CategoricalDataPoint() { Category = "C4", Value = null });

            this.scatterLineSeries.DataPoints.Add(new ScatterDataPoint() { XValue = 4, YValue = null });
            // << radchartview-empty-data-points-creating_an_empty_data_point_in_code-cs

            // >> radchartview-empty-data-points-populating_with_data-cs
            var dataItems = new ObservableCollection<PlotInfo>();
            // add other data points here
            dataItems.Add(new PlotInfo() { Category = "Category 4", Value = null });
            // add other data points here
            // << radchartview-empty-data-points-populating_with_data-cs
        }



        // >> radchartview-empty-data-points-defining_the_data_point_model-cs
        public class PlotInfo
        {
            public string Category { get; set; }
            public double? Value { get; set; }
        }
        // << radchartview-empty-data-points-defining_the_data_point_model-cs


    }
}