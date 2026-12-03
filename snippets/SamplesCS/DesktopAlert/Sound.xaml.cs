using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.DesktopAlert
{
    public partial class Sound : Window
    {
        public Sound()
        {
            this.InitializeComponent();
        }

        // >> raddesktopalert-sound-example_1_show_desktop_alert_with_sound-cs
        void ShowAlert()
        {
            var alert = new RadDesktopAlert();
            alert.Header = "MAIL NOTIFICATION";
            alert.ShowDuration = 3000;
            alert.Sound = System.Media.SystemSounds.Beep;

            RadDesktopAlertManager manager = new RadDesktopAlertManager();
            manager.ShowAlert(alert);
        }
        // << raddesktopalert-sound-example_1_show_desktop_alert_with_sound-cs

        // >> raddesktopalert-sound-example_2_play_custom_sound-cs
        public class CustomDesktopAlert : RadDesktopAlert
        {
            protected override void PlaySound()
            {
                string soundFilePath = "../../mySound.wav";
                System.Media.SoundPlayer player = new System.Media.SoundPlayer(soundFilePath);
                player.Load();
                player.Play();
            }
        }
        // << raddesktopalert-sound-example_2_play_custom_sound-cs
    }
}