Imports System.Windows
Imports Telerik.Windows.Controls.ScheduleView
Imports System

Namespace WpfApplication.SamplesCS.ScheduleView
    Public Partial Class FeaturesRecurrenceRecurrencesDraggingrecurrentappointment
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub ConfigureDraggingRecurrence()
            ' >> radscheduleview-features-recurrence-recurrences-draggingrecurrentappointment-block_1-vb
            Dim reviewApp = New Appointment() With {
    .Subject = "Review",
    .Start = New DateTime(2013, 9, 30, 9, 0, 0),
    .[End] = New DateTime(2013, 9, 30, 9, 30, 0)
}
            reviewApp.RecurrenceRule = New RecurrenceRule(New RecurrencePattern() With {
.Frequency = RecurrenceFrequency.Weekly,
.DaysOfWeekMask = RecurrenceDays.Monday Or RecurrenceDays.Wednesday,
.MaxOccurrences = 10
})
            ' << radscheduleview-features-recurrence-recurrences-draggingrecurrentappointment-block_1-vb
        End Sub

    End Class
End Namespace
