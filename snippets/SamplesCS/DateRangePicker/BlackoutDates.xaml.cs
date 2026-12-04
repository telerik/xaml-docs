using Telerik.Windows.Controls;
using System;
using System.Collections.ObjectModel;
using System.Windows;

namespace WpfApplication.SamplesCS.DateRangePicker
{
    public partial class BlackoutDates : Window
    {
        public BlackoutDates()
        {
            this.InitializeComponent();
        }

        private RadDateRangePicker dateRangePicker = new RadDateRangePicker();

        void SetBlackoutDates()
        {
            // >> raddaterangepicker-blackout-dates-blackout_the_weekends_of_the_current_month-cs
            var weekends = new ObservableCollection<DateTime>();
            var daysInMonth = DateTime.DaysInMonth(DateTime.Today.Year, DateTime.Today.Month);
            var startDate = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            for (int i = 0; i < daysInMonth; i++)
            {
                var currentDate = startDate.AddDays(i);
                if (currentDate.DayOfWeek == DayOfWeek.Saturday || currentDate.DayOfWeek == DayOfWeek.Sunday)
                {
                    weekends.Add(currentDate);
                }
            }
            this.dateRangePicker.BlackoutDates = weekends;
            // << raddaterangepicker-blackout-dates-blackout_the_weekends_of_the_current_month-cs
        }
    }
}