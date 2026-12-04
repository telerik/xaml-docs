using System;
using Telerik.Charting;
using System.Windows;
using System.Collections.ObjectModel;
using Telerik.Windows.Controls;

namespace WpfApplication.SamplesCS.ChartView
{
    public partial class SeriesCartesianchartSeriesBubbleSeriesScatterbubbleseries : Window
    {
        public SeriesCartesianchartSeriesBubbleSeriesScatterbubbleseries()
        {
            this.InitializeComponent();
        }

        // >> radchartview-series-cartesianchart-series-bubble-series-scatterbubbleseries-block_2-cs
        public class PlotInfo
        {
            public double XVal { get; set; }
            public double YVal { get; set; }
            public double Size { get; set; }
        }

        void SetDataContext()
        {
            this.DataContext = new ObservableCollection<PlotInfo>
            {
                new PlotInfo { XVal = 4, YVal = 20, Size = 50, },
        	    //....
            };
        }
        // << radchartview-series-cartesianchart-series-bubble-series-scatterbubbleseries-block_2-cs
    }

    // >> radchartview-series-cartesianchart-series-bubble-series-scatterbubbleseries-block_6-cs
    public class CustomBubbleSizeSelector2 : ChartBubbleSizeSelector
    {
        public static double SelectBubbleSize(double bubbleSize)
        {
            return Math.Abs(bubbleSize) / 1000;
        }

        public override RadSize SelectBubbleSize(IBubbleDataPoint dataPoint)
        {
            double size = SelectBubbleSize(dataPoint.BubbleSize.Value);
            return new RadSize(size, size);
        }
    }
    // << radchartview-series-cartesianchart-series-bubble-series-scatterbubbleseries-block_6-cs

}