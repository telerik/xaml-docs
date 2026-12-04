Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.DesktopAlert
    Public Partial Class Sound
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> raddesktopalert-sound-example_1_show_desktop_alert_with_sound-vb
        Private Sub ShowAlert()
            Dim alert = New RadDesktopAlert()
            alert.Header = "MAIL NOTIFICATION"
            alert.ShowDuration = 3000
            alert.Sound = System.Media.SystemSounds.Beep

            Dim manager As RadDesktopAlertManager = New RadDesktopAlertManager()
            manager.ShowAlert(alert)
        End Sub
        ' << raddesktopalert-sound-example_1_show_desktop_alert_with_sound-vb

        ' >> raddesktopalert-sound-example_2_play_custom_sound-vb
        Public Class CustomDesktopAlert
            Inherits RadDesktopAlert
            Protected Overrides Sub PlaySound()
                Dim soundFilePath = "../../mySound.wav"
                Dim player As System.Media.SoundPlayer = New System.Media.SoundPlayer(soundFilePath)
                player.Load()
                player.Play()
            End Sub
        End Class
        ' << raddesktopalert-sound-example_2_play_custom_sound-vb
    End Class
End Namespace
