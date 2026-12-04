using Telerik.Windows.Controls;
using System.Windows;
using Controls = Telerik.Windows.Controls;

namespace WpfApplication.SamplesCS.RadialMenu
{
    public partial class EventsOverview : Window
    {
        public EventsOverview()
        {
            this.InitializeComponent();
        }

        // >> radradialmenu-events-overview-block_1-cs
        private void RadRadialMenu_Navigating(object sender, Controls.RadialMenuNavigatingEventArgs e)
        {
            // Auto-size menu items only when they are more than 2
            if (e.MenuItemTarget != null && e.MenuItemTarget.ChildItems.Count <= 2)
            {
                e.AutoSizeMenuItems = false;
            }
        }
        // << radradialmenu-events-overview-block_1-cs

    }
}