using System;
using System.Collections.ObjectModel;
using System.Windows;
using Telerik.Windows.Controls;

namespace WpfApplication.SamplesCS.Sparkline
{
    public partial class GettingStartedSparklineGettingStarted : Window
    {
        public GettingStartedSparklineGettingStarted()
        {
            this.InitializeComponent();
            // >> radsparkline-getting-started-sparkline-getting-started-block_3-cs
            var randomNumberGenerator = new Random();
            var source = new ObservableCollection<PlotInfo>();
            for (int i = 0; i < 30; i++)
            {
                source.Add(new PlotInfo() { XValue = i, YValue = randomNumberGenerator.Next(100, 300) });
            }
            this.sparkline.ItemsSource = source;
            // << radsparkline-getting-started-sparkline-getting-started-block_3-cs
        }

        // >> radsparkline-getting-started-sparkline-getting-started-block_1-cs
        public class PlotInfo
        {
            public double YValue { get; set; }
            public double XValue { get; set; }
        }
        // << radsparkline-getting-started-sparkline-getting-started-block_1-cs



    }
}