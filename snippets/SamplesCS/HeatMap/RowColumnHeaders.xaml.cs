using Telerik.Windows.Controls;
using System.Windows;
using System;
using System.Collections.ObjectModel;

namespace WpfApplication.SamplesCS.HeatMap
{
    public partial class RowColumnHeaders : Window
    {
        public RowColumnHeaders()
        {
            this.InitializeComponent();
        }

        public partial class MainWindow
        {
            private void InitializeComponent() { }
        }

        // >> radheatmap-row-column-headers-example_3_creating_the_model-cs
        public class TempInfo
        {
            public int Year { get; set; }
            public string Month { get; set; }
            public double Temperature { get; set; }
        }
        // << radheatmap-row-column-headers-example_3_creating_the_model-cs

        // >> radheatmap-row-column-headers-example_4_populating_the_radheatmap_control-cs
        public partial class MainWindow : Window
        {
            public MainWindow()
            {
                this.InitializeComponent();
                this.PrepareData();
            }

            private void PrepareData()
            {
                int year = 2018;
                string[] months = new string[6] { "Jan", "Feb", "Mar", "Apr", "May", "Jun" };
                var randomNumberGenerator = new Random();

                var source = new ObservableCollection<TempInfo>();
                for (int i = 0; i < months.Length; i++)
                {
                    for (int k = 0; k < 6; k++)
                    {
                        var info = new TempInfo() { Year = year + k, Month = months[i], Temperature = randomNumberGenerator.Next(10, 300) };
                        source.Add(info);
                    }
                }

                this.DataContext = source;
            }
        }
        // << radheatmap-row-column-headers-example_4_populating_the_radheatmap_control-cs
    }
}