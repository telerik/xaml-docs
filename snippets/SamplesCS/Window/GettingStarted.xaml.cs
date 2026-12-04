using Telerik.Windows.Controls;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace WpfApplication.SamplesCS.RadWindowCode
{
    public partial class GettingStarted : Window
    {
        public GettingStarted()
        {
            this.InitializeComponent();
        }

        void RadWindowSamples()
        {
            // >> radwindow-getting-started-block_2-cs
            RadWindow radWindow = new RadWindow();
            radWindow.Width = 400;
            radWindow.Height = 300;
            // << radwindow-getting-started-block_2-cs

            // >> radwindow-getting-started-block_4-cs
            radWindow.Show();
            // << radwindow-getting-started-block_4-cs

            // >> radwindow-getting-started-block_6-cs
            Grid grid = new Grid();
            grid.Background = new SolidColorBrush(Color.FromArgb(255, 240, 255, 255));
            radWindow.Content = grid;
            // << radwindow-getting-started-block_6-cs

            // >> radwindow-getting-started-block_8-cs
            RadWindow.Alert("Hello!");
            // << radwindow-getting-started-block_8-cs

            // >> radwindow-getting-started-block_10-cs
            RadWindow.Confirm(new DialogParameters()
            {
                Content = "Are you sure?"
            });
            // << radwindow-getting-started-block_10-cs

            // >> radwindow-getting-started-block_12-cs
            RadWindow.Prompt(new DialogParameters()
            {
                Content = "Enter your name:"
            });
            // << radwindow-getting-started-block_12-cs
        }

    }

    public class RadWindowControl : RadWindow
    {
    }
}