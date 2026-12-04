Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.DesktopAlert
    Public Partial Class Moving
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub SetMoving()
            ' >> raddesktopalert-moving-enable_moving-vb
            Dim alert As RadDesktopAlert = New RadDesktopAlert()
            alert.CanMove = True
            ' << raddesktopalert-moving-enable_moving-vb

            ' >> raddesktopalert-moving-enable_moving_using_desktopalertparameters-vb
            Dim manager = New RadDesktopAlertManager()
            manager.ShowAlert(New DesktopAlertParameters With {
    .CanMove = False,
    .Header = "Message",
    .Content = "A new message has arrived!"
})
            ' << raddesktopalert-moving-enable_moving_using_desktopalertparameters-vb
        End Sub
    End Class
End Namespace
