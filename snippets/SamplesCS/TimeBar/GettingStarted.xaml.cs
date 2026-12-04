using System;
using System.Collections.Generic;
using System.Windows;
using Telerik.Windows.Controls;
using Telerik.Windows.Controls.TimeBar;

namespace WpfApplication.SamplesCS.TimeBar
{
    public partial class GettingStarted : Window
    {
        public GettingStarted()
        {
            this.InitializeComponent();
            // >> radtimebar-getting-started-block_2-cs
            RadTimeBar timeBar = new RadTimeBar();
            timeBar.BeginInit();
            timeBar.PeriodStart = new DateTime(2019, 1, 1, 12, 0, 0);
            timeBar.PeriodEnd = new DateTime(2019, 12, 31, 23, 59, 59);
            timeBar.Intervals.Add(new YearInterval());
            timeBar.Intervals.Add(new MonthInterval());
            timeBar.Intervals.Add(new WeekInterval());
            timeBar.Intervals.Add(new DayInterval());
            timeBar.EndInit();
            // << radtimebar-getting-started-block_2-cs


        }


        void Wrapper()
        {
            // >> radtimebar-getting-started-block_5-cs
            RadTimeBar timeBar = new RadTimeBar();
            timeBar.BeginInit();
            timeBar.PeriodStart = new DateTime(2019, 1, 1, 12, 0, 0);
            timeBar.PeriodEnd = new DateTime(2019, 12, 31, 23, 59, 59);
            timeBar.VisiblePeriodStart = new DateTime(2019, 3, 14, 23, 59, 59);
            timeBar.VisiblePeriodEnd = new DateTime(2019, 11, 11, 12, 0, 0);
            timeBar.Intervals.Add(new YearInterval());
            timeBar.Intervals.Add(new MonthInterval());
            timeBar.Intervals.Add(new WeekInterval());
            timeBar.Intervals.Add(new DayInterval());
            timeBar.EndInit();
            // << radtimebar-getting-started-block_5-cs
        }

        void Wrapper3()
        {
            // >> radtimebar-getting-started-block_8-cs
            RadTimeBar timeBar = new RadTimeBar();
            timeBar.BeginInit();
            timeBar.PeriodStart = new DateTime(2019, 1, 1, 12, 0, 0);
            timeBar.PeriodEnd = new DateTime(2019, 12, 31, 23, 59, 59);
            timeBar.VisiblePeriodStart = new DateTime(2019, 3, 14, 12, 0, 0);
            timeBar.VisiblePeriodEnd = new DateTime(2019, 11, 11, 23, 59, 59);
            timeBar.SelectionStart = new DateTime(2019, 6, 1, 12, 0, 0);
            timeBar.SelectionEnd = new DateTime(2019, 8, 25, 23, 59, 59);
            timeBar.Intervals.Add(new YearInterval());
            timeBar.Intervals.Add(new MonthInterval());
            timeBar.Intervals.Add(new WeekInterval());
            timeBar.Intervals.Add(new DayInterval());
            timeBar.EndInit();
            // << radtimebar-getting-started-block_8-cs
        }

        void Wrapper4()
        {
            // >> radtimebar-getting-started-block_11-cs
            RadTimeBar timeBar = new RadTimeBar();
            timeBar.BeginInit();
            timeBar.PeriodStart = new DateTime(2019, 1, 1, 12, 0, 0);

            timeBar.PeriodEnd = new DateTime(2019, 12, 31, 23, 59, 59);
            timeBar.VisiblePeriodStart = new DateTime(2019, 3, 14, 12, 0, 0);
            timeBar.VisiblePeriodEnd = new DateTime(2019, 11, 11, 23, 59, 59);
            timeBar.SelectionStart = new DateTime(2019, 6, 1, 12, 0, 0);
            timeBar.SelectionEnd = new DateTime(2019, 8, 25, 23, 59, 59);
            timeBar.Intervals.Add(new YearInterval());
            timeBar.Intervals.Add(new MonthInterval());
            timeBar.Intervals.Add(new WeekInterval());
            timeBar.Intervals.Add(new DayInterval());
            timeBar.EndInit();
            timeBar.Content = new RadLinearSparkline();
            // << radtimebar-getting-started-block_11-cs
        }



        // >> radtimebar-getting-started-block_13-cs
        private static Random r = new Random();

        // You can decide where to use this method. 
        // For example, you can call it after the InitializeComponent() call of the view where the control is used (ex: MainWindow.xaml.cs).
        private void SetupSparkLineSource()
        {
            List<int> data = new List<int>();
            DateTime startDate = new DateTime(2019, 1, 1, 12, 0, 0);
            DateTime endDate = new DateTime(2019, 12, 31, 23, 59, 59);
            for (DateTime currentDate = startDate; currentDate <= endDate; currentDate = currentDate.AddDays(15))
            {
                data.Add(r.Next(0, 60));
            }
            this.sparkline.ItemsSource = data;
        }
        // << radtimebar-getting-started-block_13-cs

    }
}