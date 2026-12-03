using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.NotifyIcon
{
    public partial class FeaturesBalloonNotifications : Window
    {
        public FeaturesBalloonNotifications()
        {
            this.InitializeComponent();
        }

        // >> radnotifyicon-features-balloon-notifications-block_2-cs
        private void OnShowNotification(object sender, RoutedEventArgs e)
        {
            this.icon.ShowBalloonTip();
        }
        // << radnotifyicon-features-balloon-notifications-block_2-cs

        private void Block3Method()
        {
            // >> radnotifyicon-features-balloon-notifications-block_3-cs
            this.icon.ShowBalloonTip("Warning", "Emergency", BalloonTipIcon.Warning, false, 15);
            // << radnotifyicon-features-balloon-notifications-block_3-cs
        }

        private void Block4Method()
        {
            // >> radnotifyicon-features-balloon-notifications-block_4-cs
            var icon = new System.Drawing.Icon("YourIconPath.ico");
            this.icon.ShowBalloonTip("Balloon Title", "Balloon Text", icon, true, false, 15);
            // << radnotifyicon-features-balloon-notifications-block_4-cs
        }

        private void Block5Method()
        {
            // >> radnotifyicon-features-balloon-notifications-block_5-cs
            this.icon.HideBalloonTip();
            // << radnotifyicon-features-balloon-notifications-block_5-cs
        }

    }
}