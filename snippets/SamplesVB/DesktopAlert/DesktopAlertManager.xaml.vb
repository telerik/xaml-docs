Imports Telerik.Windows.Controls
Imports Telerik.Windows.Controls.Animation
Imports System
Imports System.Collections
Imports System.Windows
Imports System.Windows.Controls
Imports System.Windows.Media

Namespace WpfApplication.SamplesCS.DesktopAlert
    Public Partial Class DesktopAlertManager
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub OnCommandExecuted(parameter As Object)
        End Sub

        Private Sub UseManager()
            ' >> raddesktopalert-desktop-alert-manager-initializing_of_raddesktopalertmanager-vb
            Dim manager = New RadDesktopAlertManager()
            manager = New RadDesktopAlertManager(AlertScreenPosition.BottomCenter)
            manager = New RadDesktopAlertManager(AlertScreenPosition.TopCenter, 5)
            manager = New RadDesktopAlertManager(AlertScreenPosition.TopRight, New Point(0, 0))
            manager = New RadDesktopAlertManager(AlertScreenPosition.BottomCenter, New Point(0, 0), 10)
            ' << raddesktopalert-desktop-alert-manager-initializing_of_raddesktopalertmanager-vb

            ' >> raddesktopalert-desktop-alert-manager-example_1_showing_raddesktopalert-vb
            Dim alert = New RadDesktopAlert With {
    .Header = "MAIL NOTIFICATION",
    .Content = "Hello, Here are two things that we noticed today on our daily meeting.",
    .Command = New DelegateCommand(AddressOf OnCommandExecuted),
    .ShowDuration = 5000
}
            manager.ShowAlert(alert)
            ' << raddesktopalert-desktop-alert-manager-example_1_showing_raddesktopalert-vb

            ' >> raddesktopalert-desktop-alert-manager-example_2_show_raddesktopalert_without_animation-vb
            manager.ShowAlert(New DesktopAlertParameters With {
    .Header = "New mail",
    .Content = "Hello, Here are two things that we noticed today on our front-end meeting",
    .Icon = New Image With {
        .Source = TryCast(Application.Current.FindResource("DesktopAlertIcon"), ImageSource),
        .Width = 48,
        .Height = 48
    },
    .IconColumnWidth = 48,
    .IconMargin = New Thickness(10, 0, 20, 0)
}, False)
            ' << raddesktopalert-desktop-alert-manager-example_2_show_raddesktopalert_without_animation-vb

            ' >> raddesktopalert-desktop-alert-manager-example_3_creating_raddesktopalert_in_mvvm-vb
            manager.ShowAlert(New DesktopAlertParameters With {
    .Header = "New mail",
    .Content = "Hello, Here are two things that we noticed today on our front-end meeting",
    .Icon = New Image With {
        .Source = TryCast(Application.Current.FindResource("DesktopAlertIcon"), ImageSource),
        .Width = 48,
        .Height = 48
    },
    .IconColumnWidth = 48,
    .IconMargin = New Thickness(10, 0, 20, 0),
    .Sound = Media.SystemSounds.Beep
})
            ' << raddesktopalert-desktop-alert-manager-example_3_creating_raddesktopalert_in_mvvm-vb

            ' >> raddesktopalert-desktop-alert-manager-example_4_closing_single_raddesktopalert-vb
            manager.CloseAlert(alert)
            ' << raddesktopalert-desktop-alert-manager-example_4_closing_single_raddesktopalert-vb

            ' >> raddesktopalert-desktop-alert-manager-example_5_closing_all_raddesktopalerts-vb
            manager.CloseAllAlerts()
            ' << raddesktopalert-desktop-alert-manager-example_5_closing_all_raddesktopalerts-vb

            ' >> raddesktopalert-desktop-alert-manager-example_6_closing_raddesktopalert_without_an_animation-vb
            manager.CloseAlert(alert, False)
            manager.CloseAllAlerts(False)
            ' << raddesktopalert-desktop-alert-manager-example_6_closing_raddesktopalert_without_an_animation-vb

            ' >> raddesktopalert-desktop-alert-manager-example_7_getting_all_opened_raddesktopalerts-vb
            Dim alerts As IEnumerable = manager.GetAllAlerts()
            ' << raddesktopalert-desktop-alert-manager-example_7_getting_all_opened_raddesktopalerts-vb

            ' >> raddesktopalert-desktop-alert-manager-example_8_applying_showanimation_fadeanimation-vb
            manager.ShowAnimation = New FadeAnimation With {
    .Direction = AnimationDirection.Out,
    .MinOpacity = 0.5R,
    .MaxOpacity = 0.9R,
    .SpeedRatio = 0.5R
}
            ' << raddesktopalert-desktop-alert-manager-example_8_applying_showanimation_fadeanimation-vb

            ' >> raddesktopalert-desktop-alert-manager-example_9_applying_showanimation_revealanimation-vb
            manager.ShowAnimation = New RevealAnimation() With {
    .Duration = TimeSpan.FromMilliseconds(1000),
    .Orientation = Orientation.Horizontal,
    .AnimationDirection = AnimationDirection.In
}
            ' << raddesktopalert-desktop-alert-manager-example_9_applying_showanimation_revealanimation-vb

            ' >> raddesktopalert-desktop-alert-manager-example_10_setting_alertsreorderanimationduration-vb
            manager.AlertsReorderAnimationDuration = 1000
            ' << raddesktopalert-desktop-alert-manager-example_10_setting_alertsreorderanimationduration-vb
        End Sub
    End Class
End Namespace
