using Telerik.Windows.Controls;
using System.Windows;
using System;
using System.Globalization;
using Telerik.Windows.Controls.ScheduleView;

namespace WpfApplication.SamplesCS.ScheduleView
{
    public partial class FeaturesViewdefinitionsConfigureVisiblerange : Window
    {
        public FeaturesViewdefinitionsConfigureVisiblerange()
        {
            this.InitializeComponent();
        }

        // >> radscheduleview-features-viewdefinitions-configure-visiblerange-block_1-cs
        protected virtual DateTime GetVisibleRangeStart(DateTime currentDate, CultureInfo culture, DayOfWeek? firstDayOfWeek) { return DateTime.Now; }

        protected virtual DateTime GetVisibleRangeEnd(DateTime currentDate, CultureInfo culture, DayOfWeek? firstDayOfWeek) { return DateTime.Now; }
        // << radscheduleview-features-viewdefinitions-configure-visiblerange-block_1-cs
    }

    // >> radscheduleview-features-viewdefinitions-configure-visiblerange-block_2-cs
    public class CustomMonthViewDefinition : MonthViewDefinition
    {
        protected override DateTime GetVisibleRangeStart(DateTime currentDate, CultureInfo culture, DayOfWeek? firstDayOfWeek)
        {
            return CalendarHelper.GetFirstDayOfWeek(currentDate, firstDayOfWeek.Value);
        }
    }
    // << radscheduleview-features-viewdefinitions-configure-visiblerange-block_2-cs

}