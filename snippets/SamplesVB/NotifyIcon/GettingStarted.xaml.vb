Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.NotifyIcon
    Public Partial Class GettingStarted
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub Block3Method()
            ' >> radnotifyicon-getting-started-block_3-vb

            ' Options for showing the icon
            icon.ShowTrayIcon = True
            icon.AddIcon()


            ' Options for hiding the icon
            icon.ShowTrayIcon = False
            icon.RemoveIcon()
            ' << radnotifyicon-getting-started-block_3-vb
        End Sub

        Private Sub Block4Method()
            ' >> radnotifyicon-getting-started-block_4-vb

            icon.UpdateIcon()
            ' << radnotifyicon-getting-started-block_4-vb
        End Sub

        Private Sub Block5Method()
            ' >> radnotifyicon-getting-started-block_5-vb

            Dim state = RadNotifyIcon.GetUserNotificationState()

            If state = UserNotificationState.AcceptsNotifications Then
                ' send notification
            End If
            ' << radnotifyicon-getting-started-block_5-vb
        End Sub

    End Class
End Namespace
