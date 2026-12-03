Imports System.Globalization
Imports System.Threading
Imports System.Windows
Imports Telerik.Windows.Controls

Namespace WpfApplication.SamplesCS.Calendar
    Public Partial Class FeaturesGlobalization
        Inherits Window
        Private calendar As RadCalendar
        Public Sub New()
            Me.InitializeComponent()
            ' >> radcalendar-features-globalization-example_1_setting_the_default_calendar_application_wide-vb
            Dim arSA = CultureInfo.CreateSpecificCulture("ar-SA")
            Thread.CurrentThread.CurrentCulture = arSA
            Thread.CurrentThread.CurrentUICulture = arSA
            arSA.DateTimeFormat.Calendar = New HijriCalendar()
            ' << radcalendar-features-globalization-example_1_setting_the_default_calendar_application_wide-vb


        End Sub
        Private Sub SetCulture()
            ' >> radcalendar-features-globalization-example_2_setting_the_calendar_for_a_specific_radcalendar_instance-vb
            Dim arSA = CultureInfo.CreateSpecificCulture("ar-SA")
            arSA.DateTimeFormat.Calendar = New HijriCalendar()
            calendar.Culture = arSA
            ' << radcalendar-features-globalization-example_2_setting_the_calendar_for_a_specific_radcalendar_instance-vb
        End Sub


    End Class
End Namespace
