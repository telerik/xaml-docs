using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Controls.ScheduleView;
using System;

namespace WpfApplication.SamplesCS.ScheduleView
{
    public partial class FeaturesRecurrenceRecurrencesDraggingrecurrentappointment : Window
    {
        public FeaturesRecurrenceRecurrencesDraggingrecurrentappointment()
        {
            this.InitializeComponent();
        }

        private void ConfigureDraggingRecurrence()
        {
            // >> radscheduleview-features-recurrence-recurrences-draggingrecurrentappointment-block_1-cs
            var reviewApp = new Appointment()
            {
                Subject = "Review",
                Start = new DateTime(2013, 9, 30, 9, 0, 0),
                End = new DateTime(2013, 9, 30, 9, 30, 0)
            };
            reviewApp.RecurrenceRule = new RecurrenceRule(
                 new RecurrencePattern()
                 {
                     Frequency = RecurrenceFrequency.Weekly,
                     DaysOfWeekMask = RecurrenceDays.Monday | RecurrenceDays.Wednesday,
                     MaxOccurrences = 10
                 }
            );
            // << radscheduleview-features-recurrence-recurrences-draggingrecurrentappointment-block_1-cs
        }

    }
}