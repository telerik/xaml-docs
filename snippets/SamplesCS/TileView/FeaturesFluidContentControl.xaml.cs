using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.TileView
{
    public partial class FeaturesFluidContentControl : Window
    {
        public FeaturesFluidContentControl()
        {
            this.InitializeComponent();
        }

        // >> radtileview-features-fluid-content-control-block_3-cs
        private void RadTileView_TileStateChanged(object sender, Telerik.Windows.RadRoutedEventArgs e)
        {
            var item = (RadTileViewItem)e.Source;
            var fluidControl = (RadFluidContentControl)item.Content;
            switch (item.TileState)
            {
                case TileViewItemState.Maximized:
                    fluidControl.State = FluidContentControlState.Large;
                    break;
                case TileViewItemState.Minimized:
                    fluidControl.State = FluidContentControlState.Small;
                    break;
                case TileViewItemState.Restored:
                    fluidControl.State = FluidContentControlState.Normal;
                    break;
            }
        }
        // << radtileview-features-fluid-content-control-block_3-cs

    }
}