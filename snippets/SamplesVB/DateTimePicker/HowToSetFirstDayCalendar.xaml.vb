Imports System
Imports System.Globalization
Imports System.Windows

Namespace WpfApplication.SamplesCS.DateTimePicker
    Public Partial Class HowToSetFirstDayCalendar
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub Example2Method()
            ' >> raddatetimepicker-how-to-set-first-day-calendar-example_2_setting_firstdayofweek-vb
            Dim cultureInfo As CultureInfo = New CultureInfo("en-US")
            cultureInfo.DateTimeFormat.FirstDayOfWeek = DayOfWeek.Friday
            Me.radDateTimePicker.Culture = cultureInfo
            ' << raddatetimepicker-how-to-set-first-day-calendar-example_2_setting_firstdayofweek-vb
        End Sub
    End Class
End Namespace
