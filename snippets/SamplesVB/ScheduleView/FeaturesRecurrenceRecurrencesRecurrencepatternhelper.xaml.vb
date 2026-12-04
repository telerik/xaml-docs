Imports System.Windows
Imports Telerik.Windows.Controls.ScheduleView
Imports Telerik.Windows.Controls.ScheduleView.ICalendar

Namespace WpfApplication.SamplesCS.ScheduleView
    Public Partial Class FeaturesRecurrenceRecurrencesRecurrencepatternhelper
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub SerializePattern()
            ' >> radscheduleview-features-recurrence-recurrences-recurrencepatternhelper-block_2-vb
            Dim pattern = New RecurrencePattern() With {
    .Frequency = RecurrenceFrequency.Daily,
    .DaysOfWeekMask = RecurrenceDays.WeekDays,
    .Interval = 3,
    .MaxOccurrences = 10
}
            ' << radscheduleview-features-recurrence-recurrences-recurrencepatternhelper-block_2-vb

            ' >> radscheduleview-features-recurrence-recurrences-recurrencepatternhelper-block_4-vb
            Dim serializedPattern = RecurrencePatternHelper.RecurrencePatternToString(pattern)
            ' << radscheduleview-features-recurrence-recurrences-recurrencepatternhelper-block_4-vb
        End Sub

        Private Sub DeserializePattern()
            ' >> radscheduleview-features-recurrence-recurrences-recurrencepatternhelper-block_6-vb
            Dim serializedPattern = "FREQ=DAILY;COUNT=10;INTERVAL=3;BYDAY=MO,TU,WE,TH,FR"
            Dim pattern As RecurrencePattern
            RecurrencePatternHelper.TryParseRecurrencePattern(serializedPattern, pattern)
            ' << radscheduleview-features-recurrence-recurrences-recurrencepatternhelper-block_6-vb
        End Sub

    End Class
End Namespace
