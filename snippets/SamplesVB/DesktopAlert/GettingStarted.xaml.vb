Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.DesktopAlert
    Public Partial Class GettingStarted
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub ShowAlert()
            ' >> raddesktopalert-getting-started-creating_raddesktopalert-vb
            Dim alert = New RadDesktopAlert()
            alert.Header = "MAIL NOTIFICATION"
            alert.Content = "Hello, Here are two things that we noticed today on our daily meeting."
            alert.ShowDuration = 3000
            ' << raddesktopalert-getting-started-creating_raddesktopalert-vb

            ' >> raddesktopalert-getting-started-showing_raddesktopalert-vb
            Dim manager As RadDesktopAlertManager = New RadDesktopAlertManager()
            manager.ShowAlert(alert)
            ' << raddesktopalert-getting-started-showing_raddesktopalert-vb
        End Sub
    End Class
End Namespace
