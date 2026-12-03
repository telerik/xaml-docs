using System;
using Telerik.Charting;
using System.Windows;
using System.Collections.ObjectModel;
using Telerik.Windows.Controls;

namespace WpfApplication.SamplesCS.ChartView
{
    public partial class SeriesCartesianchartSeriesAreaSeriesScattersplineareaseries : Window
    {
        public SeriesCartesianchartSeriesAreaSeriesScattersplineareaseries()
        {
            this.InitializeComponent();
        }

        // >> radchartview-series-cartesianchart-series-area-series-scattersplineareaseries-example_2_defining_the_view_model-cs
        public class PlotInfo
        {
            public double XValue { get; set; }
            public double YValue { get; set; }
        }

        void SetDataContext()
        {
            //.......
            this.DataContext = new ObservableCollection<PlotInfo>
            {
                new PlotInfo() { XValue = 0, YValue = 2},
            	//....
            };
        }
        // << radchartview-series-cartesianchart-series-area-series-scattersplineareaseries-example_2_defining_the_view_model-cs
    }
}