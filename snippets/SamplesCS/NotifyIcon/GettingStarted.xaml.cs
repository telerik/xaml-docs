using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.NotifyIcon
{
    public partial class GettingStarted : Window
    {
        public GettingStarted()
        {
            this.InitializeComponent();
        }

        private void Block3Method()
        {
            // >> radnotifyicon-getting-started-block_3-cs

            // Options for showing the icon
            this.icon.ShowTrayIcon = true;
            this.icon.AddIcon();


            // Options for hiding the icon
            this.icon.ShowTrayIcon = false;
            this.icon.RemoveIcon();
            // << radnotifyicon-getting-started-block_3-cs
        }

        private void Block4Method()
        {
            // >> radnotifyicon-getting-started-block_4-cs

            this.icon.UpdateIcon();
            // << radnotifyicon-getting-started-block_4-cs
        }

        private void Block5Method()
        {
            // >> radnotifyicon-getting-started-block_5-cs

            var state = RadNotifyIcon.GetUserNotificationState();

            if (state == UserNotificationState.AcceptsNotifications)
            {
                // send notification
            }
            // << radnotifyicon-getting-started-block_5-cs
        }

    }
}