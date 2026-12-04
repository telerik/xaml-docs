using System;
using Telerik.Charting;
using System.Windows;
using System.Collections.Generic;
using Telerik.Windows.Controls;
using Telerik.Windows.Controls.ChartView;

namespace WpfApplication.SamplesCS.ChartView
{
    public partial class MainPage : Window
    {
        // >> radchartview-axes-datetimeaxes-example_2_setting_the_binding_in_code_behind-cs
        public MainPage()
        {
            InitializeComponent();
            DateTime lastDate = DateTime.Now;
            double[] lastVal = new double[] { 25, 50, 45, 16, 45 };

            List<ChartDataObject> dataSouce = new List<ChartDataObject>();
            for (int i = 0; i < 5; ++i)
            {
                ChartDataObject obj = new ChartDataObject { Date = lastDate.AddMonths(1), Value = lastVal[i] };
                dataSouce.Add(obj);
                lastDate = obj.Date;
            }
            LineSeries series = (LineSeries)this.chart.Series[0];
            series.CategoryBinding = new PropertyNameDataPointBinding() { PropertyName = "Date" };
            series.ValueBinding = new PropertyNameDataPointBinding() { PropertyName = "Value" };

            series.ItemsSource = dataSouce;
        }
        // << radchartview-axes-datetimeaxes-example_2_setting_the_binding_in_code_behind-cs

        // >> radchartview-axes-datetimeaxes-example_3_creating_the_businesses_object-cs
        public class ChartDataObject
        {
            public DateTime Date
            {
                get;
                set;
            }
            public double Value
            {
                get;
                set;
            }
        }
        // << radchartview-axes-datetimeaxes-example_3_creating_the_businesses_object-cs
    }
}