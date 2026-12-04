using Telerik.Windows.Controls;
using Telerik.Windows.Controls.Animation;
using System;
using System.Collections;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace WpfApplication.SamplesCS.DesktopAlert
{
    public partial class DesktopAlertManager : Window
    {
        public DesktopAlertManager()
        {
            this.InitializeComponent();
        }

        private void OnCommandExecuted(object parameter)
        {
        }

        void UseManager()
        {
            // >> raddesktopalert-desktop-alert-manager-initializing_of_raddesktopalertmanager-cs
            var manager = new RadDesktopAlertManager();
            manager = new RadDesktopAlertManager(AlertScreenPosition.BottomCenter);
            manager = new RadDesktopAlertManager(AlertScreenPosition.TopCenter, 5);
            manager = new RadDesktopAlertManager(AlertScreenPosition.TopRight, new Point(0, 0));
            manager = new RadDesktopAlertManager(AlertScreenPosition.BottomCenter, new Point(0, 0), 10);
            // << raddesktopalert-desktop-alert-manager-initializing_of_raddesktopalertmanager-cs

            // >> raddesktopalert-desktop-alert-manager-example_1_showing_raddesktopalert-cs
            var alert = new RadDesktopAlert
            {
                Header = "MAIL NOTIFICATION",
                Content = "Hello, Here are two things that we noticed today on our daily meeting.",
                Command = new DelegateCommand(this.OnCommandExecuted),
                ShowDuration = 5000,
            };
            manager.ShowAlert(alert);
            // << raddesktopalert-desktop-alert-manager-example_1_showing_raddesktopalert-cs

            // >> raddesktopalert-desktop-alert-manager-example_2_show_raddesktopalert_without_animation-cs
            manager.ShowAlert(new DesktopAlertParameters
            {
                Header = "New mail",
                Content = "Hello, Here are two things that we noticed today on our front-end meeting",
                Icon = new Image { Source = Application.Current.FindResource("DesktopAlertIcon") as ImageSource, Width = 48, Height = 48 },
                IconColumnWidth = 48,
                IconMargin = new Thickness(10, 0, 20, 0)
            }, false);
            // << raddesktopalert-desktop-alert-manager-example_2_show_raddesktopalert_without_animation-cs

            // >> raddesktopalert-desktop-alert-manager-example_3_creating_raddesktopalert_in_mvvm-cs
            manager.ShowAlert(new DesktopAlertParameters
            {
                Header = "New mail",
                Content = "Hello, Here are two things that we noticed today on our front-end meeting",
                Icon = new Image { Source = Application.Current.FindResource("DesktopAlertIcon") as ImageSource, Width = 48, Height = 48 },
                IconColumnWidth = 48,
                IconMargin = new Thickness(10, 0, 20, 0),
                Sound = System.Media.SystemSounds.Beep
            });
            // << raddesktopalert-desktop-alert-manager-example_3_creating_raddesktopalert_in_mvvm-cs

            // >> raddesktopalert-desktop-alert-manager-example_4_closing_single_raddesktopalert-cs
            manager.CloseAlert(alert);
            // << raddesktopalert-desktop-alert-manager-example_4_closing_single_raddesktopalert-cs

            // >> raddesktopalert-desktop-alert-manager-example_5_closing_all_raddesktopalerts-cs
            manager.CloseAllAlerts();
            // << raddesktopalert-desktop-alert-manager-example_5_closing_all_raddesktopalerts-cs

            // >> raddesktopalert-desktop-alert-manager-example_6_closing_raddesktopalert_without_an_animation-cs
            manager.CloseAlert(alert, false);
            manager.CloseAllAlerts(false);
            // << raddesktopalert-desktop-alert-manager-example_6_closing_raddesktopalert_without_an_animation-cs

            // >> raddesktopalert-desktop-alert-manager-example_7_getting_all_opened_raddesktopalerts-cs
            IEnumerable alerts = manager.GetAllAlerts();
            // << raddesktopalert-desktop-alert-manager-example_7_getting_all_opened_raddesktopalerts-cs

            // >> raddesktopalert-desktop-alert-manager-example_8_applying_showanimation_fadeanimation-cs
            manager.ShowAnimation = new FadeAnimation
            {
                Direction = AnimationDirection.Out,
                MinOpacity = 0.5d,
                MaxOpacity = 0.9d,
                SpeedRatio = 0.5d
            };
            // << raddesktopalert-desktop-alert-manager-example_8_applying_showanimation_fadeanimation-cs

            // >> raddesktopalert-desktop-alert-manager-example_9_applying_showanimation_revealanimation-cs
            manager.ShowAnimation = new RevealAnimation()
            {
                Duration = TimeSpan.FromMilliseconds(1000),
                Orientation = Orientation.Horizontal,
                AnimationDirection = AnimationDirection.In,
            };
            // << raddesktopalert-desktop-alert-manager-example_9_applying_showanimation_revealanimation-cs

            // >> raddesktopalert-desktop-alert-manager-example_10_setting_alertsreorderanimationduration-cs
            manager.AlertsReorderAnimationDuration = 1000;
            // << raddesktopalert-desktop-alert-manager-example_10_setting_alertsreorderanimationduration-cs
        }
    }
}