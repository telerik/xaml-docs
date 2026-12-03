using Telerik.Windows.Controls;
using System.Windows;
using System;

namespace WpfApplication.SamplesCS.ScheduleView
{
    public partial class FeaturesViewdefinitionsSpecificproperties : Window
    {
        public FeaturesViewdefinitionsSpecificproperties()
        {
            this.InitializeComponent();
        }

        private WeekViewDefinition weekDefinition = new WeekViewDefinition();
        private TimelineViewDefinition timelineDefinition = new TimelineViewDefinition();

        private void ConfigureViewDefinitions()
        {
            // >> radscheduleview-features-viewdefinitions-specificproperties-block_2-cs
            weekDefinition.ShowWeekGroupHeaders = true;
            weekDefinition.WeekGroupHeaderStringFormat = "Week number {0}, {1:D}";
            // << radscheduleview-features-viewdefinitions-specificproperties-block_2-cs

            // >> radscheduleview-features-viewdefinitions-specificproperties-block_5-cs
            timelineDefinition.DayStartTime = new TimeSpan(13, 00, 0);
            timelineDefinition.DayEndTime = new TimeSpan(14, 30, 0);
            timelineDefinition.ApplyStartEndTimeToEachDay = true;
            // << radscheduleview-features-viewdefinitions-specificproperties-block_5-cs
        }

    }
}