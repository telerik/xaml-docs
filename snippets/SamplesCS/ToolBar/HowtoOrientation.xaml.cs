using Telerik.Windows.Controls;
using System.Windows;
using System.Windows.Controls;

namespace WpfApplication.SamplesCS.ToolBar
{
    public partial class HowtoOrientation : Window
    {
        public HowtoOrientation()
        {
            this.InitializeComponent();
        }

        // >> radtoolbar-howto-orientation-block_2-cs

        private void ToggleOrientation_Click(object sender, RoutedEventArgs e)
        {
            if (this.myToolbarTray.Orientation == Orientation.Horizontal)
            {
                this.myToolbarTray.Orientation = Orientation.Vertical;
                this.myToolbarTray.VerticalAlignment = VerticalAlignment.Stretch;
                this.myToolbarTray.HorizontalAlignment = HorizontalAlignment.Left;
                this.myToolbar.Orientation = Orientation.Vertical;
                this.myToolbar.VerticalAlignment = VerticalAlignment.Stretch;
                this.myToolbar.HorizontalAlignment = HorizontalAlignment.Left;
            }
            else
            {
                this.myToolbarTray.Orientation = Orientation.Horizontal;
                this.myToolbarTray.VerticalAlignment = VerticalAlignment.Top;
                this.myToolbarTray.HorizontalAlignment = HorizontalAlignment.Stretch;
                this.myToolbar.Orientation = Orientation.Horizontal;
                this.myToolbar.VerticalAlignment = VerticalAlignment.Top;
                this.myToolbar.HorizontalAlignment = HorizontalAlignment.Stretch;
            }
        }
        // << radtoolbar-howto-orientation-block_2-cs

    }
}