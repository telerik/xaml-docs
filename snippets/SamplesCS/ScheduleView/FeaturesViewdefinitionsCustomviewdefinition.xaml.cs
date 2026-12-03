using Telerik.Windows.Controls;
using System.Windows;
using System;

namespace WpfApplication.SamplesCS.ScheduleView
{
    public partial class FeaturesViewdefinitionsCustomviewdefinition : Window
    {
        public FeaturesViewdefinitionsCustomviewdefinition()
        {
            this.InitializeComponent();
        }
        class MyCustomGroup : DayViewDefinition
        {
            // >> radscheduleview-features-viewdefinitions-customviewdefinition-block_3-cs
            protected override DateGroupDescription DateGroupDescription
            {
                get
                {
                    return new MyGroupDescription();
                }
            }
            // << radscheduleview-features-viewdefinitions-customviewdefinition-block_3-cs

            // >> radscheduleview-features-viewdefinitions-customviewdefinition-block_5-cs
            protected override string FormatGroupHeaderName(IFormatProvider formatInfo, object groupName)
            {
                var date = (DateTime)groupName;
                return String.Format("{0} {1}", date.DayOfWeek, date.Day);
            }
            // << radscheduleview-features-viewdefinitions-customviewdefinition-block_5-cs

            // >> radscheduleview-features-viewdefinitions-customviewdefinition-block_7-cs
            protected override string FormatVisibleRangeText(IFormatProvider formatInfo,
                    DateTime rangeStart, DateTime rangeEnd, DateTime currentDate)
            {
                return String.Format("Start: {0}.{1}, End: {2}.{3}",
                    rangeStart.Day, rangeStart.Month, rangeEnd.Day, rangeEnd.Month);
            }
            // << radscheduleview-features-viewdefinitions-customviewdefinition-block_7-cs

            // >> radscheduleview-features-viewdefinitions-customviewdefinition-block_9-cs
            protected override bool GetShowWeekGroupHeaders()
            {
                return true;
            }
            // << radscheduleview-features-viewdefinitions-customviewdefinition-block_9-cs

            // >> radscheduleview-features-viewdefinitions-customviewdefinition-block_11-cs
            protected override DateTime GetVisibleRangeStart(DateTime dateTime,
            System.Globalization.CultureInfo culture, DayOfWeek? firstDayOfWeek)
            {
                return dateTime;
            }

            protected override DateTime GetVisibleRangeEnd(DateTime dateTime,
                System.Globalization.CultureInfo culture, DayOfWeek? firstDayOfWeek)
            {
                return dateTime.AddDays(5);
            }
            // << radscheduleview-features-viewdefinitions-customviewdefinition-block_11-cs
        }




    }
    // >> radscheduleview-features-viewdefinitions-customviewdefinition-block_1-cs
    class MyGroupDescription : DateGroupDescription
    {
        public override TimeSpan GroupLength
        {
            get
            {
                return TimeSpan.FromDays(2);
            }
        }
    }
    // << radscheduleview-features-viewdefinitions-customviewdefinition-block_1-cs
}