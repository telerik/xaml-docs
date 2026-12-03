Imports System.Windows
Imports Telerik.Windows.Controls.ScheduleView
Imports System

Namespace WpfApplication.SamplesCS.ScheduleView
    Public Partial Class FeaturesRecurrenceRecurrencesRecurrencepattern
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub CopyPattern()
            ' >> radscheduleview-features-recurrence-recurrences-recurrencepattern-block_2-vb
            Dim pattern = New RecurrencePattern() With {
    .Frequency = RecurrenceFrequency.Monthly,
    .MaxOccurrences = 10
}
            Dim lCopyPattern = pattern.Copy()
            ' << radscheduleview-features-recurrence-recurrences-recurrencepattern-block_2-vb
        End Sub

        Private Sub CopyFromPattern()
            ' >> radscheduleview-features-recurrence-recurrences-recurrencepattern-block_4-vb
            Dim pattern = New RecurrencePattern() With {
    .Frequency = RecurrenceFrequency.Monthly,
    .MaxOccurrences = 10
}
            Dim newPattern = New RecurrencePattern()
            newPattern.CopyFrom(pattern)
            ' << radscheduleview-features-recurrence-recurrences-recurrencepattern-block_4-vb
        End Sub

        Private Sub ConfigureRecurrenceRules()
            ' >> radscheduleview-features-recurrence-recurrences-recurrencepattern-block_6-vb
            Dim startDate = New DateTime(2011, 05, 11, 10, 0, 0)
            Dim appointment = New Appointment() With {
    .Start = startDate,
    .[End] = startDate.AddHours(2),
    .Subject = "Example"
}
            ' << radscheduleview-features-recurrence-recurrences-recurrencepattern-block_6-vb

            If True Then
                ' >> radscheduleview-features-recurrence-recurrences-recurrencepattern-block_8-vb
                Dim pattern = New RecurrencePattern() With {
    .Frequency = RecurrenceFrequency.Daily
}
                appointment.RecurrenceRule = New RecurrenceRule(pattern)
                ' << radscheduleview-features-recurrence-recurrences-recurrencepattern-block_8-vb
            End If

            If True Then
                ' >> radscheduleview-features-recurrence-recurrences-recurrencepattern-block_10-vb
                Dim pattern = New RecurrencePattern() With {
    .Frequency = RecurrenceFrequency.Weekly,
    .DaysOfWeekMask = RecurrenceDays.WeekDays
}
                appointment.RecurrenceRule = New RecurrenceRule(pattern)
                ' << radscheduleview-features-recurrence-recurrences-recurrencepattern-block_10-vb
            End If

            If True Then
                ' >> radscheduleview-features-recurrence-recurrences-recurrencepattern-block_12-vb
                Dim pattern = New RecurrencePattern() With {
    .Frequency = RecurrenceFrequency.Daily,
    .DaysOfWeekMask = RecurrenceDays.EveryDay,
    .Interval = 3
}
                appointment.RecurrenceRule = New RecurrenceRule(pattern)
                ' << radscheduleview-features-recurrence-recurrences-recurrencepattern-block_12-vb
            End If

            If True Then
                ' >> radscheduleview-features-recurrence-recurrences-recurrencepattern-block_14-vb
                Dim pattern = New RecurrencePattern() With {
    .DaysOfMonth = New Integer() {5},
    .Frequency = RecurrenceFrequency.Monthly,
    .Interval = 2
}
                appointment.RecurrenceRule = New RecurrenceRule(pattern)
                ' << radscheduleview-features-recurrence-recurrences-recurrencepattern-block_14-vb
            End If

            If True Then
                ' >> radscheduleview-features-recurrence-recurrences-recurrencepattern-block_16-vb
                Dim pattern = New RecurrencePattern() With {
    .DayOrdinal = 2,
    .DaysOfWeekMask = RecurrenceDays.Monday,
    .Frequency = RecurrenceFrequency.Monthly,
    .Interval = 2
}
                appointment.RecurrenceRule = New RecurrenceRule(pattern)
                ' << radscheduleview-features-recurrence-recurrences-recurrencepattern-block_16-vb
            End If

            If True Then
                ' >> radscheduleview-features-recurrence-recurrences-recurrencepattern-block_18-vb
                Dim pattern = New RecurrencePattern() With {
    .Frequency = RecurrenceFrequency.Yearly,
    .MonthOfYear = 11,
    .DaysOfMonth = New Integer() {13}
}
                appointment.RecurrenceRule = New RecurrenceRule(pattern)
                ' << radscheduleview-features-recurrence-recurrences-recurrencepattern-block_18-vb
            End If

            If True Then
                ' >> radscheduleview-features-recurrence-recurrences-recurrencepattern-block_20-vb
                Dim pattern = New RecurrencePattern() With {
    .Frequency = RecurrenceFrequency.Daily,
    .MaxOccurrences = 3
}
                appointment.RecurrenceRule = New RecurrenceRule(pattern)
                ' << radscheduleview-features-recurrence-recurrences-recurrencepattern-block_20-vb
            End If

            If True Then
                ' >> radscheduleview-features-recurrence-recurrences-recurrencepattern-block_22-vb
                Dim pattern = New RecurrencePattern() With {
    .Frequency = RecurrenceFrequency.Daily,
    .RecursUntil = New DateTime(2011, 05, 24, 10, 0, 0)
}
                appointment.RecurrenceRule = New RecurrenceRule(pattern)
                ' << radscheduleview-features-recurrence-recurrences-recurrencepattern-block_22-vb
            End If
        End Sub

    End Class
End Namespace
