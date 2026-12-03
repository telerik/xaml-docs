using System.Windows.Controls;
using System;
using System.Collections.Generic;
using Telerik.Windows.Controls;

namespace WpfApplication.SamplesCS.HeatMap
{
    public partial class ColorizersUserControl2 : UserControl
    {
        public ColorizersUserControl2()
        {
            this.InitializeComponent();
        }

        public partial class MainPage
        {
            private RadHeatMap radHeatMap = new RadHeatMap();
            private void InitializeComponent() { }
        }

        public partial class MainPage
        {
            // >> radheatmap-colorizers-heatmapdesaturationcolorizer-categorical-cs
            public MainPage()
            {
                InitializeComponent();
                radHeatMap.Definition.ItemsSource = CreateWeatherData();
            }

            public List<MonthlyTemp> CreateWeatherData()
            {
                var time = new DateTime(2004, 1, 1);
                var result = new List<MonthlyTemp>();
                Random r = new Random();

                for (int i = 0; i < 5; i++)
                {
                    for (int a = 0; a < 3; a++)
                    {
                        result.Add(new MonthlyTemp(time, r.Next(0, 10)));
                        time = time.AddMonths(1);
                    }
                    for (int a = 0; a < 3; a++)
                    {
                        result.Add(new MonthlyTemp(time, r.Next(10, 20)));
                        time = time.AddMonths(1);
                    }
                    for (int a = 0; a < 3; a++)
                    {
                        result.Add(new MonthlyTemp(time, r.Next(20, 30)));
                        time = time.AddMonths(1);
                    }
                    for (int a = 0; a < 3; a++)
                    {
                        result.Add(new MonthlyTemp(time, r.Next(10, 20)));
                        time = time.AddMonths(1);
                    }
                }
                return result;
            }

            public class MonthlyTemp
            {
                public DateTime Time { get; set; }
                public double Temp { get; set; }
                public MonthlyTemp(DateTime time, double temp)
                {
                    this.Time = time;
                    this.Temp = temp;
                }
            }
            // << radheatmap-colorizers-heatmapdesaturationcolorizer-categorical-cs
        }
    }
}
