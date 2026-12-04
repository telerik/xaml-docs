using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.DesktopAlert
{
    public partial class Moving : Window
    {
        public Moving()
        {
            this.InitializeComponent();
        }

        void SetMoving()
        {
            // >> raddesktopalert-moving-enable_moving-cs
            RadDesktopAlert alert = new RadDesktopAlert();
            alert.CanMove = true;
            // << raddesktopalert-moving-enable_moving-cs

            // >> raddesktopalert-moving-enable_moving_using_desktopalertparameters-cs
            var manager = new RadDesktopAlertManager();
            manager.ShowAlert(new DesktopAlertParameters
            {
                CanMove = false,
                Header = "Message",
                Content = "A new message has arrived!"
            });
            // << raddesktopalert-moving-enable_moving_using_desktopalertparameters-cs
        }
    }
}