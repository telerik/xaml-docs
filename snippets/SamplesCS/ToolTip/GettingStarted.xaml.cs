using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.ToolTipCode
{
    public partial class GettingStarted : Window
    {
        public GettingStarted()
        {
            this.InitializeComponent();
        }

        private void Block2Wrapper()
        {
            // >> radtooltip-getting-started-block_2-cs
            RadToolTipService.SetToolTipContent(this.ellipse, "RadToolTip enables you to specify&#x0a;tooltips on various UI controls.");
            RadToolTipService.SetPlacement(this.ellipse, System.Windows.Controls.Primitives.PlacementMode.Center);
            // << radtooltip-getting-started-block_2-cs
        }

    }
}