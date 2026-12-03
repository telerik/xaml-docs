using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Telerik.Windows.Controls;
using Telerik.Windows.Controls.Calendar;

namespace WpfApplication.SamplesCS.Calendar
{
    public partial class StylesAndTemplatesDaytemplateselector : Window
    {
        public StylesAndTemplatesDaytemplateselector()
        {
            // this.InitializeComponent();
        }
        // >> radcalendar-styles-and-templates-daytemplateselector-block_1-cs
        public class DayButtonTemplateSelector : DataTemplateSelector
        {

        }
        // << radcalendar-styles-and-templates-daytemplateselector-block_1-cs



    }

    public class DayButtonTemplateSelector : DataTemplateSelector
    {
        // >> radcalendar-styles-and-templates-daytemplateselector-block_2-cs
        public DataTemplate DefaultTemplate { get; set; }
        public DataTemplate BookedDayTemplate { get; set; }
        public DataTemplate SpecialHolidayTemplate { get; set; }

        public List<DateTime> BookedDays { get; set; }
        public List<DateTime> SpecialHolidays { get; set; }

        public override DataTemplate SelectTemplate(object item, DependencyObject container)
        {
            var calendarButton = item as CalendarButtonContent;
            var currDate = calendarButton.Date;
            if (calendarButton.ButtonType == CalendarButtonType.Date)
            {
                if (this.BookedDays.Any(a => a.Date.Day == currDate.Day))
                {
                    return this.BookedDayTemplate;
                }

                if (this.SpecialHolidays.Any(a => a.Date.Day == currDate.Day))
                {
                    return this.SpecialHolidayTemplate;
                }
            }

            return this.DefaultTemplate;
        }
        // << radcalendar-styles-and-templates-daytemplateselector-block_2-cs
    }

}