using System;
using Telerik.Charting;
using System.Windows;
using System.Collections.ObjectModel;
using Telerik.Windows.Controls;

namespace WpfApplication.SamplesCS.ChartView
{
    public partial class SeriesCartesianchartSeriesBarSeriesRangebarseries : Window
    {
        public SeriesCartesianchartSeriesBarSeriesRangebarseries()
        {
            this.InitializeComponent();
        }

        // >> radchartview-series-cartesianchart-series-bar-series-rangebarseries-example_2_defining_the_view_model-cs
        public class PlotInfo
        {
            public string Category { get; set; }
            public double HighValue { get; set; }
            public double LowValue { get; set; }
        }

        void SetDataContext()
        {
            //.......
            this.DataContext = new ObservableCollection<PlotInfo>
            {
                new PlotInfo() { Category = "January", HighValue = 5, LowValue = 0},
            	//....
            };
        }
        // << radchartview-series-cartesianchart-series-bar-series-rangebarseries-example_2_defining_the_view_model-cs
    }
}