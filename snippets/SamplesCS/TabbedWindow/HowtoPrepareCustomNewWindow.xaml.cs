using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.TabbedWindow
{
    public partial class HowtoPrepareCustomNewWindow : Window
    {
        public HowtoPrepareCustomNewWindow()
        {
            this.InitializeComponent();
        }

        // >> radtabbedwindow-howto-prepare-custom-new-window-block_1-cs
        public partial class CustomTabbedWindow : RadTabbedWindow
        {
            protected override RadTabbedWindow PrepareNewWindow()
            {
                var window = new CustomTabbedWindow();
                return window;
            }
        }
        // << radtabbedwindow-howto-prepare-custom-new-window-block_1-cs

    }
}