using Telerik.Windows.Controls;
using System.Windows;
using System.Windows.Controls;

namespace WpfApplication.SamplesCS.ToolBar
{
    public partial class HowtoEnableToolbarItems : Window
    {
        public HowtoEnableToolbarItems()
        {
            this.InitializeComponent();
        }

        private void Block2Wrapper()
        {
            // >> radtoolbar-howto-enable-toolbar-items-block_2-cs
            foreach (object o in toolbar.Items)
            {
                Control control = o as Control;
                if (control != null)
                {
                    control.IsEnabled = false;
                }
            }
            // << radtoolbar-howto-enable-toolbar-items-block_2-cs
        }

    }
}