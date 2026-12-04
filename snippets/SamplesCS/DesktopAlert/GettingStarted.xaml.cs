using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.DesktopAlert
{
    public partial class GettingStarted : Window
    {
        public GettingStarted()
        {
            this.InitializeComponent();
        }

        void ShowAlert()
        {
            // >> raddesktopalert-getting-started-creating_raddesktopalert-cs
            var alert = new RadDesktopAlert();
            alert.Header = "MAIL NOTIFICATION";
            alert.Content = "Hello, Here are two things that we noticed today on our daily meeting.";
            alert.ShowDuration = 3000;
            // << raddesktopalert-getting-started-creating_raddesktopalert-cs

            // >> raddesktopalert-getting-started-showing_raddesktopalert-cs
            RadDesktopAlertManager manager = new RadDesktopAlertManager();
            manager.ShowAlert(alert);
            // << raddesktopalert-getting-started-showing_raddesktopalert-cs
        }
    }
}