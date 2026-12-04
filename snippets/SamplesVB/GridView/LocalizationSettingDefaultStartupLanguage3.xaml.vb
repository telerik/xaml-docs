Imports System.Globalization
Imports System.Threading
Imports System.Windows
Imports Telerik.Windows.Controls

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class LocalizationSettingDefaultStartupLanguage3
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub


        Private Sub SetStartupLanguage()
            ' >> radgridview-localization-setting-default-startup-language3-block_2-vb
            Thread.CurrentThread.CurrentCulture = New CultureInfo("es")
            Thread.CurrentThread.CurrentUICulture = New CultureInfo("es")
            ' << radgridview-localization-setting-default-startup-language3-block_2-vb
        End Sub
    End Class
End Namespace
