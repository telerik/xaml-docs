Imports Telerik.Windows.Controls
Imports System
Imports System.Collections.ObjectModel
Imports System.Windows

Namespace WpfApplication.SamplesCS.DateRangePicker
    Public Partial Class BlackoutDates
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private dateRangePicker As RadDateRangePicker = New RadDateRangePicker()

        Private Sub SetBlackoutDates()
            ' >> raddaterangepicker-blackout-dates-blackout_the_weekends_of_the_current_month-vb
            Dim weekends = New ObservableCollection(Of Date)()
            Dim daysInMonth = Date.DaysInMonth(Date.Today.Year, Date.Today.Month)
            Dim startDate = New DateTime(Date.Today.Year, Date.Today.Month, 1)
            For i = 0 To daysInMonth - 1
                Dim currentDate = startDate.AddDays(i)
                If currentDate.DayOfWeek = DayOfWeek.Saturday OrElse currentDate.DayOfWeek = DayOfWeek.Sunday Then
                    weekends.Add(currentDate)
                End If
            Next
            dateRangePicker.BlackoutDates = weekends
            ' << raddaterangepicker-blackout-dates-blackout_the_weekends_of_the_current_month-vb
        End Sub
    End Class
End Namespace
