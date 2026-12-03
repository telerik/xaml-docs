using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Controls.ScheduleView;
using System;

namespace WpfApplication.SamplesCS.ScheduleView
{
    public partial class FeaturesRecurrenceRecurrencesRecurrencerule : Window
    {
        public FeaturesRecurrenceRecurrencesRecurrencerule()
        {
            this.InitializeComponent();
        }

        private void ConfigureRecurrenceRule()
        {
            // >> radscheduleview-features-recurrence-recurrences-recurrencerule-block_1-cs
            var startDate = new DateTime(2011, 05, 11, 10, 0, 0);
            var fitnessAppointment = new Appointment()
            {
                Start = startDate,
                End = startDate.AddHours(2),
                Subject = "Fitness"
            };
            var recurrencePattern = new RecurrencePattern()
            {
                Frequency = RecurrenceFrequency.Weekly,
                MaxOccurrences = 30,
                DaysOfWeekMask = RecurrenceDays.Monday | RecurrenceDays.Wednesday | RecurrenceDays.Friday
            };
            fitnessAppointment.RecurrenceRule = new RecurrenceRule(recurrencePattern);
            // << radscheduleview-features-recurrence-recurrences-recurrencerule-block_1-cs
        }

        private void ConfigureRecurrenceRuleExceptions()
        {
            // >> radscheduleview-features-recurrence-recurrences-recurrencerule-block_3-cs
            var startDate = new DateTime(2011, 05, 11, 10, 0, 0);
            var fitnessAppointment = new Appointment()
            {
                Start = startDate,
                End = startDate.AddHours(2),
                Subject = "Fitness"
            };
            // << radscheduleview-features-recurrence-recurrences-recurrencerule-block_3-cs

            // >> radscheduleview-features-recurrence-recurrences-recurrencerule-block_5-cs
            var recurrencePattern = new RecurrencePattern()
            {
                Frequency = RecurrenceFrequency.Daily,
                DaysOfWeekMask = RecurrenceDays.Wednesday,
                MaxOccurrences = 10
            };
            // << radscheduleview-features-recurrence-recurrences-recurrencerule-block_5-cs

            // >> radscheduleview-features-recurrence-recurrences-recurrencerule-block_7-cs
            var rule = new RecurrenceRule(recurrencePattern);
            // << radscheduleview-features-recurrence-recurrences-recurrencerule-block_7-cs

            // >> radscheduleview-features-recurrence-recurrences-recurrencerule-block_9-cs
            var exceptionDate = fitnessAppointment.Copy();

            exceptionDate.Start = fitnessAppointment.Start.AddDays(-1);
            exceptionDate.End = fitnessAppointment.End.AddDays(-1);
            rule.AddException(startDate, exceptionDate);
            // << radscheduleview-features-recurrence-recurrences-recurrencerule-block_9-cs

            // >> radscheduleview-features-recurrence-recurrences-recurrencerule-block_11-cs
            fitnessAppointment.RecurrenceRule = rule;
            // << radscheduleview-features-recurrence-recurrences-recurrencerule-block_11-cs
        }

    }
}