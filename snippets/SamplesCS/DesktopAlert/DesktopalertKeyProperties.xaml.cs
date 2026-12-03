using Telerik.Windows.Controls;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace WpfApplication.SamplesCS.DesktopAlert
{
    public partial class DesktopalertKeyProperties : Window
    {
        public DesktopalertKeyProperties()
        {
            this.InitializeComponent();

        }

        private void OnCommandExecuted(object parameter)
        {
        }

        void Example1()
        {
            // >> raddesktopalert-desktopalert-key-properties-example_1_setting_header-cs
            var alert = new RadDesktopAlert();
            alert.Header = "Mail Notification";
            // << raddesktopalert-desktopalert-key-properties-example_1_setting_header-cs
        }

        void Example2()
        {
            // >> raddesktopalert-desktopalert-key-properties-example_2_setting_content-cs
            var alert = new RadDesktopAlert();
            alert.Content = "Hello, Here are two things that we noticed today on our front-end meeting";
            // << raddesktopalert-desktopalert-key-properties-example_2_setting_content-cs
        }

        void Example3()
        {
            // >> raddesktopalert-desktopalert-key-properties-example_3_setting_showduration-cs
            var alert = new RadDesktopAlert();
            alert.ShowDuration = 3000;
            // << raddesktopalert-desktopalert-key-properties-example_3_setting_showduration-cs
        }

        void Example4()
        {
            // >> raddesktopalert-desktopalert-key-properties-example_4_setting_icon-cs
            var alert = new RadDesktopAlert();
            // the "DesktopAlertIcon" in the example below points to a Telerik's ImageSource resource defined in the XAML, similar to this: <ImageSource x:Key="DesktopAlertIcon">pack://application:,,,/Telerik.Windows.Controls.Navigation;component/Themes/Images/DesktopAlertIconFlatBlack.png</ImageSource>
            ImageSource icon = Application.Current.FindResource("DesktopAlertIcon") as ImageSource;
            alert.Icon = new Image { Source = icon, Width = 48, Height = 48 };
            // << raddesktopalert-desktopalert-key-properties-example_4_setting_icon-cs
        }

        void Example5()
        {
            // >> raddesktopalert-desktopalert-key-properties-example_5_setting_iconcolumnwidth-cs
            var alert = new RadDesktopAlert();
            alert.IconColumnWidth = 75;
            // << raddesktopalert-desktopalert-key-properties-example_5_setting_iconcolumnwidth-cs
        }

        void Example6()
        {
            // >> raddesktopalert-desktopalert-key-properties-example_6_setting_iconmargin-cs
            var alert = new RadDesktopAlert();
            alert.IconMargin = new Thickness(0, 0, 10, 10);
            // << raddesktopalert-desktopalert-key-properties-example_6_setting_iconmargin-cs
        }

        void Example7()
        {
            // >> raddesktopalert-desktopalert-key-properties-example_7_setting_command-cs
            var alert = new RadDesktopAlert();
            alert.Command = new DelegateCommand(this.OnCommandExecuted);
            // << raddesktopalert-desktopalert-key-properties-example_7_setting_command-cs
        }

        void Example8()
        {
            // >> raddesktopalert-desktopalert-key-properties-example_8_setting_canautoclose-cs
            var alert = new RadDesktopAlert();
            alert.CanAutoClose = true;
            // << raddesktopalert-desktopalert-key-properties-example_8_setting_canautoclose-cs
        }

        void Example9()
        {
            // >> raddesktopalert-desktopalert-key-properties-example_9_setting_canautoclose_using_desktopalertparameters-cs
            var manager = new RadDesktopAlertManager();
            manager.ShowAlert(new DesktopAlertParameters
            {
                CanAutoClose = false,
                Header = "Message",
                Content = "A new message has arrived!"
            });
            // << raddesktopalert-desktopalert-key-properties-example_9_setting_canautoclose_using_desktopalertparameters-cs
        }

        void Example10()
        {
            // >> raddesktopalert-desktopalert-key-properties-example_10_setting_showclosebutton-cs
            var alert = new RadDesktopAlert();
            alert.ShowCloseButton = false;
            // << raddesktopalert-desktopalert-key-properties-example_10_setting_showclosebutton-cs
        }

        void Example11()
        {
            // >> raddesktopalert-desktopalert-key-properties-example_11_setting_showmenubutton-cs
            var alert = new RadDesktopAlert();
            alert.ShowMenuButton = false;
            // << raddesktopalert-desktopalert-key-properties-example_11_setting_showmenubutton-cs
        }

        void Example12()
        {
            // >> raddesktopalert-desktopalert-key-properties-example_12_setting_showintaskswitcher-cs
            var alert = new RadDesktopAlert();
            alert.ShowInTaskSwitcher = false;
            // << raddesktopalert-desktopalert-key-properties-example_12_setting_showintaskswitcher-cs
        }
    }
}