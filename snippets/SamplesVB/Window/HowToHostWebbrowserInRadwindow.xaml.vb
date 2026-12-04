Imports Telerik.Windows.Controls
Imports System
Imports System.Windows
Imports System.Windows.Controls
Imports Telerik.Windows.Controls.Navigation

Namespace WpfApplication.SamplesCS.RadWindowCode
    Public Partial Class HowToHostWebbrowserInRadwindow
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub ShowWebBrowserWindow()
            ' >> radwindow-how-to-host-webbrowser-in-radwindow-block_2-vb
            Dim window = New RadWindow With {
    .Content = New WebBrowser With {
        .Source = New Uri("http://www.telerik.com/")
    },
    .Width = 700,
    .Height = 500
}
            RadWindowInteropHelper.SetAllowTransparency(window, False)
            window.Show()
            ' << radwindow-how-to-host-webbrowser-in-radwindow-block_2-vb
        End Sub

    End Class
End Namespace
