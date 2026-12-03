using System;
using Telerik.Charting;
using System.Windows;
using System.Collections.ObjectModel;
using Telerik.Windows.Controls;

namespace WpfApplication.SamplesCS.ChartView
{
    public partial class FeaturesChartseriesprovider : Window
    {
        public FeaturesChartseriesprovider()
        {
            this.InitializeComponent();
        }

        // >> radchartview-features-chartseriesprovider-example_4_the_chart_s_view_models_set_up-cs
        public class DataItem
        {
            public string Category { get; set; }

            public double Value { get; set; }
        }

        public class SeriesViewModel
        {
            public ObservableCollection<DataItem> Items { get; set; }
        }

        public class MainViewModel
        {
            public ObservableCollection<SeriesViewModel> Data
            {
                get;
                set;
            }

            public MainViewModel()
            {
                this.Data = new ObservableCollection<SeriesViewModel>()
                   {
                       new SeriesViewModel()
                       {
                           Items = new ObservableCollection<DataItem>()
                           {
                               new DataItem() { Category = "A", Value = 5},
                               new DataItem() { Category = "B", Value = 7},
                               new DataItem() { Category = "C", Value = 6},
                               new DataItem() { Category = "D", Value = 8}
                           }
                       },
                       new SeriesViewModel()
                       {
                           Items = new ObservableCollection<DataItem>()
                           {
                               new DataItem() { Category = "A", Value = 15},
                               new DataItem() { Category = "B", Value = 18},
                               new DataItem() { Category = "C", Value = 19},
                               new DataItem() { Category = "D", Value = 23}
                           }
                       },
                       new SeriesViewModel()
                       {
                           Items = new ObservableCollection<DataItem>()
                           {
                               new DataItem() { Category = "A", Value = 21},
                               new DataItem() { Category = "B", Value = 25},
                               new DataItem() { Category = "C", Value = 26},
                               new DataItem() { Category = "D", Value = 25}
                           }
                       }
                   };
            }
        }
        // << radchartview-features-chartseriesprovider-example_4_the_chart_s_view_models_set_up-cs
    }
}