using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Controls.ScheduleView;
using System;

namespace WpfApplication.SamplesCS.ScheduleView
{
    public partial class FeaturesRecurrenceRecurrencesOverview : Window
    {
        public FeaturesRecurrenceRecurrencesOverview()
        {
            this.InitializeComponent();
        }

        private void ConfigureRecurrence()
        {
            // >> radscheduleview-features-recurrence-recurrences-overview-block_1-cs
            var startDate = new DateTime(2011, 05, 11, 10, 0, 0);
            var appointment = new Appointment()
            {
                Start = startDate,
                End = startDate.AddMinutes(30),
                Subject = "Daily appointment"
            };
            // << radscheduleview-features-recurrence-recurrences-overview-block_1-cs

            // >> radscheduleview-features-recurrence-recurrences-overview-block_3-cs
            var pattern = new RecurrencePattern()
            {
                Frequency = RecurrenceFrequency.Daily,
                DaysOfWeekMask = RecurrenceDays.EveryDay,
                MaxOccurrences = 4
            };
            // << radscheduleview-features-recurrence-recurrences-overview-block_3-cs

            // >> radscheduleview-features-recurrence-recurrences-overview-block_5-cs
            appointment.RecurrenceRule = new RecurrenceRule(pattern);
            // << radscheduleview-features-recurrence-recurrences-overview-block_5-cs

            // >> radscheduleview-features-recurrence-recurrences-overview-block_7-cs
            appointment.RecurrenceRule.AddException(new DateTime(2011, 05, 14, 10, 0, 0));
            // << radscheduleview-features-recurrence-recurrences-overview-block_7-cs

            // >> radscheduleview-features-recurrence-recurrences-overview-block_9-cs
            var exceptionAppointment = (Appointment)appointment.Copy();
            exceptionAppointment.Start = new DateTime(2011, 05, 18, 11, 0, 0);
            exceptionAppointment.End = exceptionAppointment.Start.AddMinutes(45);
            appointment.RecurrenceRule.AddException(new DateTime(2011, 05, 15, 10, 0, 0), exceptionAppointment);
            // << radscheduleview-features-recurrence-recurrences-overview-block_9-cs
        }

    }
}