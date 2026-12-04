using System;
using Telerik.Charting;
using System.Windows;
using System.Collections.ObjectModel;
using Telerik.Windows.Controls;

namespace WpfApplication.SamplesCS.ChartView
{
    public partial class FeaturesRadlegendSupport : Window
    {
        public FeaturesRadlegendSupport()
        {
            this.InitializeComponent();
            // >> radchartview-features-radlegend-support-example_6_setting_the_seriesprovider_source-cs
            this.seriesProvider.Source = GetData();
            // << radchartview-features-radlegend-support-example_6_setting_the_seriesprovider_source-cs
        }

        // >> radchartview-features-radlegend-support-example_4_defining_the_models-cs
        public class SeriesInfo
        {
            public string SeriesName { get; set; }
            public ObservableCollection<PlotInfo> Items { get; set; }
        }

        public class PlotInfo
        {
            public double Value { get; set; }
            public string Category { get; set; }
        }
        // << radchartview-features-radlegend-support-example_4_defining_the_models-cs

        // >> radchartview-features-radlegend-support-example_5_populating_with_data-cs
        private static Random r = new Random();
        private ObservableCollection<SeriesInfo> GetData()
        {
            var source = new ObservableCollection<SeriesInfo>();
            for (int i = 0; i < 5; i++)
            {
                var seriesInfo = new SeriesInfo() { SeriesName = "Series " + i, Items = new ObservableCollection<PlotInfo>() };
                for (int k = 0; k < 10; k++)
                {
                    seriesInfo.Items.Add(new PlotInfo() { Category = "C" + k, Value = r.Next(100, 300) });
                }
                source.Add(seriesInfo);
            }

            return source;
        }
        // << radchartview-features-radlegend-support-example_5_populating_with_data-cs


    }
}