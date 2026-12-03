using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.RibbonView
{
    public partial class FeaturesSimplifiedRibbon : Window
    {
        public FeaturesSimplifiedRibbon()
        {
            this.InitializeComponent();
            // >> radribbonview-features-simplified-ribbon-block_3-cs
            this.ribbonView.LayoutMode = RibbonLayout.Simplified;

            // or

            RibbonCommands.ToggleLayoutModeCommand.Execute(null, this.ribbonView);
            // << radribbonview-features-simplified-ribbon-block_3-cs
        }



    }
}