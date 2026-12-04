using Telerik.Windows.Controls;
using SamplesCS;
using System.Windows;

namespace WpfApplication.SamplesCS.DesktopAlert
{
    public partial class ShowOnCurrentScreen : Window
    {
        public ShowOnCurrentScreen()
        {
            this.InitializeComponent();
        }

        void AttachToMainWindow()
        {
            // >> raddesktopalert-show-on-current-screen-attach_the_raddesktopalertmanager_to_the_mainwindow-cs
            var manager = new RadDesktopAlertManager();
            manager.Attach(App.Current.MainWindow);
            // << raddesktopalert-show-on-current-screen-attach_the_raddesktopalertmanager_to_the_mainwindow-cs
        }

        void AttachToDependencyObject()
        {
            // >> raddesktopalert-show-on-current-screen-attach_the_raddesktopalertmanager_to_a_dependencyobject-cs
            var manager = new RadDesktopAlertManager();
            manager.Attach(this.LayoutRoot);
            // << raddesktopalert-show-on-current-screen-attach_the_raddesktopalertmanager_to_a_dependencyobject-cs

            // >> raddesktopalert-show-on-current-screen-detach_the_raddesktopalertmanager-cs
            manager.Detach();
            // << raddesktopalert-show-on-current-screen-detach_the_raddesktopalertmanager-cs
        }
    }
}