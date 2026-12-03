using System;
using Telerik.Charting;
using System.Windows;
using System.Collections.ObjectModel;
using Telerik.Windows.Controls;

namespace WpfApplication.SamplesCS.ChartView
{
    public partial class SeriesPiechartSeriesDoughnutseries : Window
    {
        public SeriesPiechartSeriesDoughnutseries()
        {
            this.InitializeComponent();
        }

        // >> radchartview-series-piechart-series-doughnutseries-example_2_defining_the_view_model-cs
        public class PlotInfo
        {
            public double Value { get; set; }
        }

        void SetDataContext()
        {
            //.......
            this.DataContext = new ObservableCollection<PlotInfo>
            {
                new PlotInfo() { Value = 43.46},
            	//....
            };
        }
        // << radchartview-series-piechart-series-doughnutseries-example_2_defining_the_view_model-cs
    }
}