using Telerik.Windows.Controls;
using System.Windows;
using GettingStarted;

namespace TabbedWindowGettingStartedWindow
{
    public partial class GettingStarted : Window
    {
        public GettingStarted()
        {

        }

        // >> radtabbedwindow-getting-started-block_4-cs
        public partial class App : Application
        {
            public App()
            {
                var tabbedWindow = new TabbedWindow();
                tabbedWindow.Header = "My Tabbed Window";
                tabbedWindow.Height = 400;
                tabbedWindow.Width = 600;
                tabbedWindow.Show();
            }
        }
        // << radtabbedwindow-getting-started-block_4-cs

    }
}

namespace GettingStarted
{
    // >> radtabbedwindow-getting-started-block_2-cs
    public partial class TabbedWindow : RadTabbedWindow
    {
        public TabbedWindow()
        {
            InitializeComponent();
        }
    }
    // << radtabbedwindow-getting-started-block_2-cs
}