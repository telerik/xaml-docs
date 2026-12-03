using Telerik.Windows.Controls;
using System;
using System.Globalization;
using System.Windows;

namespace WpfApplication.SamplesCS.DateTimePicker
{
    public partial class HowToSetFirstDayCalendar : Window
    {
        public HowToSetFirstDayCalendar()
        {
            this.InitializeComponent();
        }

        private void Example2Method()
        {
            // >> raddatetimepicker-how-to-set-first-day-calendar-example_2_setting_firstdayofweek-cs
            CultureInfo cultureInfo = new CultureInfo("en-US");
            cultureInfo.DateTimeFormat.FirstDayOfWeek = DayOfWeek.Friday;
            this.radDateTimePicker.Culture = cultureInfo;
            // << raddatetimepicker-how-to-set-first-day-calendar-example_2_setting_firstdayofweek-cs
        }
    }
}