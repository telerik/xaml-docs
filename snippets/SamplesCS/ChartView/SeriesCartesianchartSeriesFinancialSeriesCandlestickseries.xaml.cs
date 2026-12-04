using System;
using Telerik.Charting;
using System.Windows;
using System.Collections.ObjectModel;
using Telerik.Windows.Controls;

namespace WpfApplication.SamplesCS.ChartView
{
    public partial class SeriesCartesianchartSeriesFinancialSeriesCandlestickseries : Window
    {
        public SeriesCartesianchartSeriesFinancialSeriesCandlestickseries()
        {
            this.InitializeComponent();
        }

        // >> radchartview-series-cartesianchart-series-financial-series-candlestickseries-example_2_defining_the_view_model-cs
        public class PlotInfo
        {
            public string Category { get; set; }
            public double Open { get; set; }
            public double Close { get; set; }
            public double Low { get; set; }
            public double High { get; set; }
        }

        void SetDataContext()
        {
            this.DataContext = new ObservableCollection<PlotInfo>
            {
                new PlotInfo() { Category = "January", Open = 5, Close = 4, Low = 2, High = 10},
        	    //....
            };
        }
        // << radchartview-series-cartesianchart-series-financial-series-candlestickseries-example_2_defining_the_view_model-cs
    }
}