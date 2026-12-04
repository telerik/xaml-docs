using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.ToolBar
{
    public partial class FeaturesRadtoolbarFeaturesOverflowItems : Window
    {
        public FeaturesRadtoolbarFeaturesOverflowItems()
        {
            this.InitializeComponent();
        }

        private RadToolBar radToolbar;

        // >> radtoolbar-features-radtoolbar-features-overflow-items-block_4-cs
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            this.radToolbar.IsOverflowOpen = true;
        }
        // << radtoolbar-features-radtoolbar-features-overflow-items-block_4-cs

        private void Block5Wrapper()
        {
            // >> radtoolbar-features-radtoolbar-features-overflow-items-block_5-cs
            object element = this.radToolbar.OverflowItems[0];
            // << radtoolbar-features-radtoolbar-features-overflow-items-block_5-cs
        }

    }
}