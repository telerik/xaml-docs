using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Controls.ScheduleView;
using System;

namespace WpfApplication.SamplesCS.ScheduleView
{
    public partial class FeaturesRecurrenceRecurrencesRecurrencepattern : Window
    {
        public FeaturesRecurrenceRecurrencesRecurrencepattern()
        {
            this.InitializeComponent();
        }

        private void CopyPattern()
        {
            // >> radscheduleview-features-recurrence-recurrences-recurrencepattern-block_1-cs
            var pattern = new RecurrencePattern()
            {
                Frequency = RecurrenceFrequency.Monthly,
                MaxOccurrences = 10
            };
            var copyPattern = pattern.Copy();
            // << radscheduleview-features-recurrence-recurrences-recurrencepattern-block_1-cs
        }

        private void CopyFromPattern()
        {
            // >> radscheduleview-features-recurrence-recurrences-recurrencepattern-block_3-cs
            var pattern = new RecurrencePattern()
            {
                Frequency = RecurrenceFrequency.Monthly,
                MaxOccurrences = 10
            };
            var newPattern = new RecurrencePattern();
            newPattern.CopyFrom(pattern);
            // << radscheduleview-features-recurrence-recurrences-recurrencepattern-block_3-cs
        }

        private void ConfigureRecurrenceRules()
        {
            // >> radscheduleview-features-recurrence-recurrences-recurrencepattern-block_5-cs
            var startDate = new DateTime(2011, 05, 11, 10, 0, 0);
            var appointment = new Appointment()
            {
                Start = startDate,
                End = startDate.AddHours(2),
                Subject = "Example"
            };
            // << radscheduleview-features-recurrence-recurrences-recurrencepattern-block_5-cs

            {
                // >> radscheduleview-features-recurrence-recurrences-recurrencepattern-block_7-cs
                var pattern = new RecurrencePattern()
                {
                    Frequency = RecurrenceFrequency.Daily
                };
                appointment.RecurrenceRule = new RecurrenceRule(pattern);
                // << radscheduleview-features-recurrence-recurrences-recurrencepattern-block_7-cs
            }

            {
                // >> radscheduleview-features-recurrence-recurrences-recurrencepattern-block_9-cs
                var pattern = new RecurrencePattern()
                {
                    Frequency = RecurrenceFrequency.Weekly,
                    DaysOfWeekMask = RecurrenceDays.WeekDays
                };
                appointment.RecurrenceRule = new RecurrenceRule(pattern);
                // << radscheduleview-features-recurrence-recurrences-recurrencepattern-block_9-cs
            }

            {
                // >> radscheduleview-features-recurrence-recurrences-recurrencepattern-block_11-cs
                var pattern = new RecurrencePattern()
                {
                    Frequency = RecurrenceFrequency.Daily,
                    DaysOfWeekMask = RecurrenceDays.EveryDay,
                    Interval = 3
                };
                appointment.RecurrenceRule = new RecurrenceRule(pattern);
                // << radscheduleview-features-recurrence-recurrences-recurrencepattern-block_11-cs
            }

            {
                // >> radscheduleview-features-recurrence-recurrences-recurrencepattern-block_13-cs
                var pattern = new RecurrencePattern()
                {
                    DaysOfMonth = new int[] { 5 },
                    Frequency = RecurrenceFrequency.Monthly,
                    Interval = 2
                };
                appointment.RecurrenceRule = new RecurrenceRule(pattern);
                // << radscheduleview-features-recurrence-recurrences-recurrencepattern-block_13-cs
            }

            {
                // >> radscheduleview-features-recurrence-recurrences-recurrencepattern-block_15-cs
                var pattern = new RecurrencePattern()
                {
                    DayOrdinal = 2,
                    DaysOfWeekMask = RecurrenceDays.Monday,
                    Frequency = RecurrenceFrequency.Monthly,
                    Interval = 2
                };
                appointment.RecurrenceRule = new RecurrenceRule(pattern);
                // << radscheduleview-features-recurrence-recurrences-recurrencepattern-block_15-cs
            }

            {
                // >> radscheduleview-features-recurrence-recurrences-recurrencepattern-block_17-cs
                var pattern = new RecurrencePattern()
                {
                    Frequency = RecurrenceFrequency.Yearly,
                    MonthOfYear = 11,
                    DaysOfMonth = new int[] { 13 }
                };
                appointment.RecurrenceRule = new RecurrenceRule(pattern);
                // << radscheduleview-features-recurrence-recurrences-recurrencepattern-block_17-cs
            }

            {
                // >> radscheduleview-features-recurrence-recurrences-recurrencepattern-block_19-cs
                var pattern = new RecurrencePattern()
                {
                    Frequency = RecurrenceFrequency.Daily,
                    MaxOccurrences = 3
                };
                appointment.RecurrenceRule = new RecurrenceRule(pattern);
                // << radscheduleview-features-recurrence-recurrences-recurrencepattern-block_19-cs
            }

            {
                // >> radscheduleview-features-recurrence-recurrences-recurrencepattern-block_21-cs
                var pattern = new RecurrencePattern()
                {
                    Frequency = RecurrenceFrequency.Daily,
                    RecursUntil = new DateTime(2011, 05, 24, 10, 0, 0)
                };
                appointment.RecurrenceRule = new RecurrenceRule(pattern);
                // << radscheduleview-features-recurrence-recurrences-recurrencepattern-block_21-cs
            }
        }

    }
}