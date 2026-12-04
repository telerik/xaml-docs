Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.DateRangePicker
    Public Partial Class CultureSettings
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private dateRangePicker As RadDateRangePicker = New RadDateRangePicker()

        Private Sub SetCulture()
            ' >> raddaterangepicker-culture-settings-setting_bulgarian_culture-vb
            dateRangePicker.Culture = New CultureInfo("bg-BG")
            ' << raddaterangepicker-culture-settings-setting_bulgarian_culture-vb
        End Sub
    End Class
End Namespace
