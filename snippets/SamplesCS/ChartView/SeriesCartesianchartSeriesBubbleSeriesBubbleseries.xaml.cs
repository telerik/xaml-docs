using System;
using Telerik.Charting;
using System.Windows;
using System.Collections.ObjectModel;
using Telerik.Windows.Controls;

namespace WpfApplication.SamplesCS.ChartView
{
    public partial class SeriesCartesianchartSeriesBubbleSeriesBubbleseries : Window
    {
        public SeriesCartesianchartSeriesBubbleSeriesBubbleseries()
        {
            this.InitializeComponent();
        }

        // >> radchartview-series-cartesianchart-series-bubble-series-bubbleseries-block_2-cs
        public class PlotInfo
        {
            public string XCat { get; set; }
            public int YVal { get; set; }
            public double Size { get; set; }
        }

        void SetDataContext()
        {
            this.DataContext = new ObservableCollection<PlotInfo>
            {
                new PlotInfo { XCat = "France", YVal = 20, Size = 50, }
        	    //....
            };
        }
        // << radchartview-series-cartesianchart-series-bubble-series-bubbleseries-block_2-cs
    }

    // >> radchartview-series-cartesianchart-series-bubble-series-bubbleseries-block_6-cs
    public class CustomBubbleSizeSelector : ChartBubbleSizeSelector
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
    // << radchartview-series-cartesianchart-series-bubble-series-bubbleseries-block_6-cs
}