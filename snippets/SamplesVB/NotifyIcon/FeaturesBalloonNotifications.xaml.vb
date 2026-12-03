Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.NotifyIcon
    Public Partial Class FeaturesBalloonNotifications
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radnotifyicon-features-balloon-notifications-block_2-vb
        Private Sub OnShowNotification(sender As Object, e As RoutedEventArgs)
            icon.ShowBalloonTip()
        End Sub
        ' << radnotifyicon-features-balloon-notifications-block_2-vb

        Private Sub Block3Method()
            ' >> radnotifyicon-features-balloon-notifications-block_3-vb
            icon.ShowBalloonTip("Warning", "Emergency", BalloonTipIcon.Warning, False, 15)
            ' << radnotifyicon-features-balloon-notifications-block_3-vb
        End Sub

        Private Sub Block4Method()
            ' >> radnotifyicon-features-balloon-notifications-block_4-vb
            Dim icon = New Drawing.Icon("YourIconPath.ico")
            Me.icon.ShowBalloonTip("Balloon Title", "Balloon Text", icon, True, False, 15)
            ' << radnotifyicon-features-balloon-notifications-block_4-vb
        End Sub

        Private Sub Block5Method()
            ' >> radnotifyicon-features-balloon-notifications-block_5-vb
            icon.HideBalloonTip()
            ' << radnotifyicon-features-balloon-notifications-block_5-vb
        End Sub

    End Class
End Namespace
