Imports System.Windows
Imports Telerik.Windows.Controls

Namespace WpfApplication.SamplesCS.Calendar
    Public Partial Class HowtoConstrainingSelectionAndVisibleDates
        Inherits Window
        Private calendar As RadCalendar
        Public Sub New()
            Me.InitializeComponent()
            ' >> radcalendar-howto-constraining-selection-and-visible-dates-block_1-vb
            If RadCalendar.IsDisplayDateValid(calendar, Date.Today) Then
                calendar.DisplayDate = Date.Today
            End If
            If RadCalendar.IsDisplayDateStartValid(calendar, Date.Today.AddDays(-13)) Then
                calendar.DisplayDateStart = Date.Today.AddDays(-13)
            End If
            If RadCalendar.IsSelectableDateStartValid(calendar, Date.Today.AddDays(-5)) Then
                calendar.SelectableDateStart = Date.Today.AddDays(-5)
            End If
            ' << radcalendar-howto-constraining-selection-and-visible-dates-block_1-vb
        End Sub


    End Class
End Namespace
