using System;
using System.Windows;
using Telerik.Windows.Controls;

namespace WpfApplication.SamplesCS.Calendar
{
    public partial class HowtoConstrainingSelectionAndVisibleDates : Window
    {
        RadCalendar calendar;
        public HowtoConstrainingSelectionAndVisibleDates()
        {
            this.InitializeComponent();
            // >> radcalendar-howto-constraining-selection-and-visible-dates-block_1-cs
            if (RadCalendar.IsDisplayDateValid(calendar, DateTime.Today))
            {
                calendar.DisplayDate = DateTime.Today;
            }
            if (RadCalendar.IsDisplayDateStartValid(calendar, DateTime.Today.AddDays(-13)))
            {
                calendar.DisplayDateStart = DateTime.Today.AddDays(-13);
            }
            if (RadCalendar.IsSelectableDateStartValid(calendar, DateTime.Today.AddDays(-5)))
            {
                calendar.SelectableDateStart = DateTime.Today.AddDays(-5);
            }
            // << radcalendar-howto-constraining-selection-and-visible-dates-block_1-cs
        }


    }
}