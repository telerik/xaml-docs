using System;
using Telerik.Charting;
using System.Windows;
using System.Collections.ObjectModel;
using Telerik.Windows.Controls;
using Telerik.Windows.Controls.ChartView;

namespace WpfApplication.SamplesCS.ChartView
{
    public partial class SeriesCartesianchartSeriesBarSeriesHistogram : Window
    {
        public SeriesCartesianchartSeriesBarSeriesHistogram()
        {
            this.InitializeComponent();
        }
    }

    class WrapperMyUserControl
    {
        class MyUserControl
        {
            ChartHistogramSource histogramSource;
            // >> radchartview-series-cartesianchart-series-bar-series-histogram-preparing_a_collection_of_numbers-cs
            public MyUserControl()
            {
                var r = new Random(0);
                var source = new ObservableCollection<double>();
                for (int i = 0; i < 50; i++)
                {
                    source.Add(r.Next(1, 25));
                }
                this.histogramSource.ItemsSource = source;
            }
            // << radchartview-series-cartesianchart-series-bar-series-histogram-preparing_a_collection_of_numbers-cs
        }
    }


    // >> radchartview-series-cartesianchart-series-bar-series-histogram-creating_the_data_model-cs
    public class HistogramPlotInfo
    {
        public double Interval { get; set; }
        public double Value { get; set; }
    }
    // << radchartview-series-cartesianchart-series-bar-series-histogram-creating_the_data_model-cs
    class MyUserControl2
    {
        ChartHistogramSource histogramSource;
        // >> radchartview-series-cartesianchart-series-bar-series-histogram-preparing_a_collection_of_custom_objects-cs
        public MyUserControl2()
        {

            var r = new Random(123456789);
            var source = new ObservableCollection<HistogramPlotInfo>();
            for (int i = 5; i < 25; i++)
            {
                double itemsCount = r.Next(1, 15);
                for (int k = 0; k < itemsCount; k++)
                {
                    source.Add(new HistogramPlotInfo() { Interval = i, Value = r.Next(10, 100) });
                }
            }
            this.histogramSource.ItemsSource = source;
        }
        // << radchartview-series-cartesianchart-series-bar-series-histogram-preparing_a_collection_of_custom_objects-cs
    }

    // >> radchartview-series-cartesianchart-series-bar-series-histogram-replacing_the_aggregate_function-cs
    public class CustomChartHistogramSource : ChartHistogramSource
    {
        protected override ChartAggregateFunction GetValueAggregateFunction()
        {
            return new ChartCountFunction();
        }
    }
    // << radchartview-series-cartesianchart-series-bar-series-histogram-replacing_the_aggregate_function-cs
}
