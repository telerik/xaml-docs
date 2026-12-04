Imports System.Windows
Imports Telerik.Windows.Controls.ScheduleView
Imports System

Namespace WpfApplication.SamplesCS.ScheduleView
    Public Partial Class FeaturesRecurrenceRecurrencesRecurrencerule
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub ConfigureRecurrenceRule()
            ' >> radscheduleview-features-recurrence-recurrences-recurrencerule-block_2-vb
            Dim startDate = New DateTime(2011, 05, 11, 10, 0, 0)
            Dim fitnessAppointment = New Appointment() With {
    .Start = startDate,
    .[End] = startDate.AddHours(2),
    .Subject = "Fitness"
}
            Dim recurrencePattern = New RecurrencePattern() With {
    .Frequency = RecurrenceFrequency.Weekly,
    .MaxOccurrences = 30,
    .DaysOfWeekMask = RecurrenceDays.Monday Or RecurrenceDays.Wednesday Or RecurrenceDays.Friday
}
            fitnessAppointment.RecurrenceRule = New RecurrenceRule(recurrencePattern)
            ' << radscheduleview-features-recurrence-recurrences-recurrencerule-block_2-vb
        End Sub

        Private Sub ConfigureRecurrenceRuleExceptions()
            ' >> radscheduleview-features-recurrence-recurrences-recurrencerule-block_4-vb
            Dim startDate = New DateTime(2011, 05, 11, 10, 0, 0)
            Dim fitnessAppointment = New Appointment() With {
    .Start = startDate,
    .[End] = startDate.AddHours(2),
    .Subject = "Fitness"
}
            ' << radscheduleview-features-recurrence-recurrences-recurrencerule-block_4-vb

            ' >> radscheduleview-features-recurrence-recurrences-recurrencerule-block_6-vb
            Dim recurrencePattern = New RecurrencePattern() With {
    .Frequency = RecurrenceFrequency.Daily,
    .DaysOfWeekMask = RecurrenceDays.Wednesday,
    .MaxOccurrences = 10
}
            ' << radscheduleview-features-recurrence-recurrences-recurrencerule-block_6-vb

            ' >> radscheduleview-features-recurrence-recurrences-recurrencerule-block_8-vb
            Dim rule = New RecurrenceRule(recurrencePattern)
            ' << radscheduleview-features-recurrence-recurrences-recurrencerule-block_8-vb

            ' >> radscheduleview-features-recurrence-recurrences-recurrencerule-block_10-vb
            Dim exceptionDate = fitnessAppointment.Copy()

            exceptionDate.Start = fitnessAppointment.Start.AddDays(-1)
            exceptionDate.End = fitnessAppointment.End.AddDays(-1)
            rule.AddException(startDate, exceptionDate)
            ' << radscheduleview-features-recurrence-recurrences-recurrencerule-block_10-vb

            ' >> radscheduleview-features-recurrence-recurrences-recurrencerule-block_12-vb
            fitnessAppointment.RecurrenceRule = rule
            ' << radscheduleview-features-recurrence-recurrences-recurrencerule-block_12-vb
        End Sub

    End Class
End Namespace
