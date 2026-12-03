Imports System.Windows
Imports System.Globalization
Imports System.Threading

Namespace WpfApplication.SamplesCS.ScheduleView
    Public Partial Class Globalization
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub ConfigureCulture()
            ' >> radscheduleview-globalization-block_2-vb
            Dim arSA = CultureInfo.CreateSpecificCulture("ar-SA")
            Thread.CurrentThread.CurrentCulture = arSA
            Thread.CurrentThread.CurrentUICulture = arSA
            arSA.DateTimeFormat.Calendar = New HijriCalendar()
            ' << radscheduleview-globalization-block_2-vb
        End Sub

    End Class
End Namespace
