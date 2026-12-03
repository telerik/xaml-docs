Imports System.Windows
Imports Telerik.Windows.Controls.ScheduleView
Imports System

Namespace WpfApplication.SamplesCS.ScheduleView
    Public Partial Class FeaturesRecurrenceRecurrencesOverview
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub ConfigureRecurrence()
            ' >> radscheduleview-features-recurrence-recurrences-overview-block_2-vb
            Dim startDate = New DateTime(2011, 05, 11, 10, 0, 0)
            Dim appointment = New Appointment() With {
    .Start = startDate,
    .[End] = startDate.AddMinutes(30),
    .Subject = "Daily appointment"
}
            ' << radscheduleview-features-recurrence-recurrences-overview-block_2-vb

            ' >> radscheduleview-features-recurrence-recurrences-overview-block_4-vb
            Dim pattern = New RecurrencePattern() With {
    .Frequency = RecurrenceFrequency.Daily,
    .DaysOfWeekMask = RecurrenceDays.EveryDay,
    .MaxOccurrences = 4
}
            ' << radscheduleview-features-recurrence-recurrences-overview-block_4-vb

            ' >> radscheduleview-features-recurrence-recurrences-overview-block_6-vb
            appointment.RecurrenceRule = New RecurrenceRule(pattern)
            ' << radscheduleview-features-recurrence-recurrences-overview-block_6-vb

            ' >> radscheduleview-features-recurrence-recurrences-overview-block_8-vb
            appointment.RecurrenceRule.AddException(New DateTime(2011, 05, 14, 10, 0, 0))
            ' << radscheduleview-features-recurrence-recurrences-overview-block_8-vb

            ' >> radscheduleview-features-recurrence-recurrences-overview-block_10-vb
            Dim exceptionAppointment = CType(appointment.Copy(), Appointment)
            exceptionAppointment.Start = New DateTime(2011, 05, 18, 11, 0, 0)
            exceptionAppointment.End = exceptionAppointment.Start.AddMinutes(45)
            appointment.RecurrenceRule.AddException(New DateTime(2011, 05, 15, 10, 0, 0), exceptionAppointment)
            ' << radscheduleview-features-recurrence-recurrences-overview-block_10-vb
        End Sub

    End Class
End Namespace
