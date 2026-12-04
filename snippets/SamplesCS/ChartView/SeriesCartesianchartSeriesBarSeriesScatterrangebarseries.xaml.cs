using System;
using System.Collections.ObjectModel;
using System.Windows;
using Telerik.Charting;
using Telerik.Windows.Controls;
using Telerik.Windows.Controls.ChartView;
using static WpfApplication.SamplesCS.ChartView.SeriesCartesianchartSeriesBarSeriesScatterrangebarseries;

namespace WpfApplication.SamplesCS.ChartView
{
    public partial class SeriesCartesianchartSeriesBarSeriesScatterrangebarseries : Window
    {
        public SeriesCartesianchartSeriesBarSeriesScatterrangebarseries()
        {
            this.InitializeComponent();
        }

        // >> radchartview-series-cartesianchart-series-bar-series-scatterrangebarseries-defining_the_data_item_model-cs
        public class ScatterBarInfo
        {
            public double HorizontalLow { get; set; }
            public double HorizontalHigh { get; set; }
            public double VerticalLow { get; set; }
            public double VerticalHigh { get; set; }

            public ScatterBarInfo(double horizontalLow, double horizontalHigh, double verticalLow, double verticalHigh)
            {
                this.HorizontalLow = horizontalLow;
                this.HorizontalHigh = horizontalHigh;
                this.VerticalLow = verticalLow;
                this.VerticalHigh = verticalHigh;
            }
        }
        // << radchartview-series-cartesianchart-series-bar-series-scatterrangebarseries-defining_the_data_item_model-cs


    }
    class MyUserControl
    {
        ScatterRangeBarSeries scatterRangeBarSeries;

        // >> radchartview-series-cartesianchart-series-bar-series-scatterrangebarseries-populating_with_data-cs
        public MyUserControl()
        {
            var source = new ObservableCollection<ScatterBarInfo>();
            source.Add(new ScatterBarInfo(0, 4, 8, 10));
            source.Add(new ScatterBarInfo(6, 10, 1, 6));
            source.Add(new ScatterBarInfo(1, 1.5, 1, 6.5));
            source.Add(new ScatterBarInfo(3, 3.5, 4, 5));
            source.Add(new ScatterBarInfo(8, 11, 7, 11));
            this.scatterRangeBarSeries.ItemsSource = source;
        }
        // << radchartview-series-cartesianchart-series-bar-series-scatterrangebarseries-populating_with_data-cs
    }
}