using Telerik.Windows.Controls;
using System.Windows;
using System;
using System.Collections.ObjectModel;

namespace WpfApplication.SamplesCS.HeatMap
{
    public partial class GettingStarted : Window
    {
        public GettingStarted()
        {
            this.InitializeComponent();
        }

        // >> radheatmap-getting-started-example_1_defining_the_model-cs
        public class TempInfo
        {
            public int Year { get; set; }
            public string Month { get; set; }
            public double Temperature { get; set; }
        }
        // << radheatmap-getting-started-example_1_defining_the_model-cs

        // >> radheatmap-getting-started-example_3_creating_the_data_and_setting_the_itemssource-cs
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

            this.categoricalDefinition.ItemsSource = source;
        }
        // << radheatmap-getting-started-example_3_creating_the_data_and_setting_the_itemssource-cs
    }
}