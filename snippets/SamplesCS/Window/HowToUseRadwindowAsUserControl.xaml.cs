using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.RadWindowCode
{
    public partial class HowToUseRadwindowAsUserControl : Window
    {
        public HowToUseRadwindowAsUserControl()
        {
            this.InitializeComponent();
        }

        // >> radwindow-how-to-use-radwindow-as-user-control-block_2-cs
        public partial class MainWindow : RadWindow
        {
            // other code
        }
        // << radwindow-how-to-use-radwindow-as-user-control-block_2-cs

        void WrapperClass()
        {
            // >> radwindow-how-to-use-radwindow-as-user-control-block_4-cs
            MainWindow window = new MainWindow();
            window.Show();
            // << radwindow-how-to-use-radwindow-as-user-control-block_4-cs
        }


        // >> radwindow-how-to-use-radwindow-as-user-control-block_7-cs
        public partial class App : Application
        {
            protected override void OnStartup(StartupEventArgs e)
            {
                MainWindow window = new MainWindow();
                window.Show();
            }
        }
        // << radwindow-how-to-use-radwindow-as-user-control-block_7-cs

    }
}