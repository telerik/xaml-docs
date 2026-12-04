using System;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using Telerik.Charting;
using Telerik.Windows.Controls;
using Telerik.Windows.Controls.ChartView;
using static WpfApplication.SamplesCS.ChartView.SeriesCartesianchartSeriesBarSeriesBoxplotseries;

namespace WpfApplication.SamplesCS.ChartView
{
    public partial class SeriesCartesianchartSeriesBarSeriesBoxplotseries : Window
    {
        public SeriesCartesianchartSeriesBarSeriesBoxplotseries()
        {
            this.InitializeComponent();
        }

        // >> radchartview-series-cartesianchart-series-bar-series-boxplotseries-example_2_defining_the_model-cs
        public class BoxPlotInfo
        {
            public string Category { get; set; }
            public double Min { get; set; }
            public double Max { get; set; }
            public double Q1Value { get; set; }
            public double Q3Value { get; set; }
            public double Median { get; set; }
        }
        // << radchartview-series-cartesianchart-series-bar-series-boxplotseries-example_2_defining_the_model-cs


    }

    class CustomUserControl : UserControl
    {
        BoxPlotSeries boxPlotSeries;
        // >> radchartview-series-cartesianchart-series-bar-series-boxplotseries-example_3_populating_the_data-cs
        public CustomUserControl()
        {

            var source = new ObservableCollection<BoxPlotInfo>()
            {
                new BoxPlotInfo() { Category = "C1", Min = 5, Max = 30, Q1Value = 10, Q3Value = 15, Median = 13 },
                new BoxPlotInfo() { Category = "C2", Min = 10, Max = 40, Q1Value = 15, Q3Value = 20, Median = 16 },
                new BoxPlotInfo() { Category = "C3", Min = 15, Max = 35, Q1Value = 20, Q3Value = 30, Median = 27 },
                new BoxPlotInfo() { Category = "C4", Min = 5, Max = 25, Q1Value = 10, Q3Value = 18, Median = 15 },
                new BoxPlotInfo() { Category = "C5", Min = 10, Max = 40, Q1Value = 15, Q3Value = 20, Median = 19 },
                new BoxPlotInfo() { Category = "C6", Min = 9, Max = 35, Q1Value = 20, Q3Value = 30, Median = 25 },
                new BoxPlotInfo() { Category = "C7", Min = 5, Max = 25, Q1Value = 10, Q3Value = 15, Median = 12 },
                new BoxPlotInfo() { Category = "C8", Min = 7, Max = 30, Q1Value = 15, Q3Value = 25, Median = 21 },
            };
            this.boxPlotSeries.ItemsSource = source;
        }
        // << radchartview-series-cartesianchart-series-bar-series-boxplotseries-example_3_populating_the_data-cs
    }

}