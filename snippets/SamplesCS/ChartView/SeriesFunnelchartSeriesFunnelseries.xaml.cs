using System;
using Telerik.Charting;
using System.Windows;
using System.Collections.ObjectModel;
using Telerik.Windows.Controls;

namespace WpfApplication.SamplesCS.ChartView
{
    public partial class SeriesFunnelchartSeriesFunnelseries : Window
    {
        public SeriesFunnelchartSeriesFunnelseries()
        {
            this.InitializeComponent();
        }

        // >> radchartview-series-funnelchart-series-funnelseries-example_2_defining_the_view_model-cs
        public class PlotInfo
        {
            public double Value { get; set; }
        }

        void SetDataContext()
        {
            //.......
            this.DataContext = new ObservableCollection<PlotInfo>
            {
                new PlotInfo() { Value = 100},
            	//....
            };
        }
        // << radchartview-series-funnelchart-series-funnelseries-example_2_defining_the_view_model-cs
    }
}