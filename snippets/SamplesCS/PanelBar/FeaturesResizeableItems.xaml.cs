using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.PanelBar
{
    public partial class FeaturesResizeableItems : Window
    {
        public FeaturesResizeableItems()
        {
            this.InitializeComponent();
            // >> radpanelbar-features-resizeable-items-block_2-cs
            radPanelBar.IsResizingEnabled = true;
            // << radpanelbar-features-resizeable-items-block_2-cs
        }



    }
}