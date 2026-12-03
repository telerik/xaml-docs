using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.RibbonView
{
    public partial class FeaturesCollapsing : Window
    {
        public FeaturesCollapsing()
        {
            this.InitializeComponent();
        }

        // >> radribbonview-features-collapsing-block_3-cs
        private void radRibbonView_CollapsedChanged(object sender, Telerik.Windows.RadRoutedEventArgs e)
        {
            RadRibbonView ribbonView = sender as RadRibbonView;
            bool isCollapsed = ribbonView.IsCollapsed;
        }
        // << radribbonview-features-collapsing-block_3-cs

    }
}