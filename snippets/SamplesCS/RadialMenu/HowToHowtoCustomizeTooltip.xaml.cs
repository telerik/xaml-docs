using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Controls.RadialMenu;

namespace WpfApplication.SamplesCS.RadialMenu
{
    public partial class HowToHowtoCustomizeTooltip : Window
    {
        public HowToHowtoCustomizeTooltip()
        {
            this.InitializeComponent();
        }

        // >> radradialmenu-how-to-howto-customize-tooltip-block_5-cs
        private void RadRadialMenu_PreviewToolTipOpen(object sender, MenuToolTipEventArgs e)
        {
            e.Placement = System.Windows.Controls.Primitives.PlacementMode.Left;
        }
        // << radradialmenu-how-to-howto-customize-tooltip-block_5-cs

    }
}