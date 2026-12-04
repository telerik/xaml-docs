using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Controls.ScheduleView;
using Telerik.Windows.Controls.ScheduleView.ICalendar;

namespace WpfApplication.SamplesCS.ScheduleView
{
    public partial class FeaturesRecurrenceRecurrencesRecurrencepatternhelper : Window
    {
        public FeaturesRecurrenceRecurrencesRecurrencepatternhelper()
        {
            this.InitializeComponent();
        }

        private void SerializePattern()
        {
            // >> radscheduleview-features-recurrence-recurrences-recurrencepatternhelper-block_1-cs
            var pattern = new RecurrencePattern()
            {
                Frequency = RecurrenceFrequency.Daily,
                DaysOfWeekMask = RecurrenceDays.WeekDays,
                Interval = 3,
                MaxOccurrences = 10
            };
            // << radscheduleview-features-recurrence-recurrences-recurrencepatternhelper-block_1-cs

            // >> radscheduleview-features-recurrence-recurrences-recurrencepatternhelper-block_3-cs
            var serializedPattern = RecurrencePatternHelper.RecurrencePatternToString(pattern);
            // << radscheduleview-features-recurrence-recurrences-recurrencepatternhelper-block_3-cs
        }

        private void DeserializePattern()
        {
            // >> radscheduleview-features-recurrence-recurrences-recurrencepatternhelper-block_5-cs
            var serializedPattern = "FREQ=DAILY;COUNT=10;INTERVAL=3;BYDAY=MO,TU,WE,TH,FR";
            RecurrencePattern pattern;
            RecurrencePatternHelper.TryParseRecurrencePattern(serializedPattern, out pattern);
            // << radscheduleview-features-recurrence-recurrences-recurrencepatternhelper-block_5-cs
        }

    }
}