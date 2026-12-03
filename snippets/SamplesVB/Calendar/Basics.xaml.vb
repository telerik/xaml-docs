Imports System
Imports System.Windows
Imports System.Windows.Controls

Namespace WpfApplication.SamplesCS.Calendar
    Public Partial Class Basics
        Inherits Window

        Public Sub New()
            Me.InitializeComponent()
            ' >> radcalendar-basics-block_2-vb
            Me.calendar.SelectedDate = Date.Today.AddDays(1)
            ' << radcalendar-basics-block_2-vb

            ' >> radcalendar-basics-block_3-vb
            'Make sure that more than one date can be selected:
            Me.calendar.SelectionMode = SelectionMode.Extended
            'Which month is it today?
            Dim thisMonthIndex = Date.Today.Month
            Dim dayOfMonth As Date = New DateTime(Date.Today.Year, thisMonthIndex, 1)
            While thisMonthIndex = dayOfMonth.Month
                'Add the date if is a Mon - Fri week day:
                If dayOfMonth.DayOfWeek <> DayOfWeek.Sunday AndAlso dayOfMonth.DayOfWeek <> DayOfWeek.Saturday Then
                    Me.calendar.SelectedDates.Add(dayOfMonth)
                End If
                dayOfMonth = dayOfMonth.AddDays(1)
            End While
            ' << radcalendar-basics-block_3-vb
        End Sub


    End Class
End Namespace
