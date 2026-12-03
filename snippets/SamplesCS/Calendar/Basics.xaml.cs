using System;
using System.Windows;
using System.Windows.Controls;
using Telerik.Windows.Controls;

namespace WpfApplication.SamplesCS.Calendar
{
    public partial class Basics : Window
    {

        public Basics()
        {
            this.InitializeComponent();
            // >> radcalendar-basics-block_2-cs
            calendar.SelectedDate = DateTime.Today.AddDays(1);
            // << radcalendar-basics-block_2-cs

            // >> radcalendar-basics-block_3-cs
            //Make sure that more than one date can be selected:
            calendar.SelectionMode = SelectionMode.Extended;
            //Which month is it today?
            int thisMonthIndex = DateTime.Today.Month;
            DateTime dayOfMonth = new DateTime(DateTime.Today.Year, thisMonthIndex, 1);
            while (thisMonthIndex == dayOfMonth.Month)
            {
                //Add the date if is a Mon - Fri week day:
                if (dayOfMonth.DayOfWeek != DayOfWeek.Sunday && dayOfMonth.DayOfWeek != DayOfWeek.Saturday)
                {
                    calendar.SelectedDates.Add(dayOfMonth);
                }
                dayOfMonth = dayOfMonth.AddDays(1);
            }
            // << radcalendar-basics-block_3-cs
        }


    }
}