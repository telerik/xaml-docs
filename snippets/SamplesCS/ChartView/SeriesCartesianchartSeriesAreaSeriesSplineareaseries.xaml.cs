using System;
using Telerik.Charting;
using System.Windows;
using System.Collections.ObjectModel;
using Telerik.Windows.Controls;

namespace WpfApplication.SamplesCS.ChartView
{
    public partial class SeriesCartesianchartSeriesAreaSeriesSplineareaseries : Window
    {
        public SeriesCartesianchartSeriesAreaSeriesSplineareaseries()
        {
            this.InitializeComponent();
        }

        // >> radchartview-series-cartesianchart-series-area-series-splineareaseries-example_2_defining_the_view_model-cs
        public class PlotInfo
        {
            public string Category { get; set; }
            public double Value { get; set; }
        }

        void SetDataContext()
        {
            //.......
            this.DataContext = new ObservableCollection<PlotInfo>
            {
                new PlotInfo() { Category = "January", Value = 2},
            	//....
            };
        }
        // << radchartview-series-cartesianchart-series-area-series-splineareaseries-example_2_defining_the_view_model-cs
    }
}