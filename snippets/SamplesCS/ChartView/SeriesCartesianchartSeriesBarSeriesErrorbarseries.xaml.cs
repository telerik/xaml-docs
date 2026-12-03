using System;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using Telerik.Charting;
using Telerik.Windows.Controls;
using Telerik.Windows.Controls.ChartView;
using static WpfApplication.SamplesCS.ChartView.SeriesCartesianchartSeriesBarSeriesErrorbarseries;

namespace WpfApplication.SamplesCS.ChartView
{
    public partial class SeriesCartesianchartSeriesBarSeriesErrorbarseries : Window
    {
        public SeriesCartesianchartSeriesBarSeriesErrorbarseries()
        {
            this.InitializeComponent();
        }

        // >> radchartview-series-cartesianchart-series-bar-series-errorbarseries-defining_the_model-cs
        public class ErrorBarInfo
        {
            public string Category { get; set; }
            public double Low { get; set; }
            public double High { get; set; }
            public double Value { get; set; }
        }
        // << radchartview-series-cartesianchart-series-bar-series-errorbarseries-defining_the_model-cs


    }

    class WrapperClassUserControl
    {
        class MyUserControl : UserControl
        {
            BarSeries errorBarSeries;
            // >> radchartview-series-cartesianchart-series-bar-series-errorbarseries-populating_the_data-cs
            public MyUserControl()
            {
                var source = new ObservableCollection<ErrorBarInfo>()
            {
                new ErrorBarInfo() { Category = "C1", Low = 5, High = 30, Value = 13 },
                new ErrorBarInfo() { Category = "C2", Low = 10, High = 40, Value = 16 },
                new ErrorBarInfo() { Category = "C3", Low = 15, High = 35, Value = 27 },
                new ErrorBarInfo() { Category = "C4", Low = 5, High = 25, Value = 15 },
                new ErrorBarInfo() { Category = "C5", Low = 10, High = 40, Value = 19 },
                new ErrorBarInfo() { Category = "C6", Low = 9, High = 35, Value = 25 },
                new ErrorBarInfo() { Category = "C7", Low = 5, High = 25, Value = 12 },
                new ErrorBarInfo() { Category = "C8", Low = 7, High = 30, Value = 21 },
            };
                this.errorBarSeries.ItemsSource = source;
            }
            // << radchartview-series-cartesianchart-series-bar-series-errorbarseries-populating_the_data-cs
        }
    }

}