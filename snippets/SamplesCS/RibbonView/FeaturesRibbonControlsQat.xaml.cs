using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows;

namespace WpfApplication.SamplesCS.RibbonView
{
    public partial class FeaturesRibbonControlsQat : Window
    {
        public FeaturesRibbonControlsQat()
        {
            this.InitializeComponent();
            // >> radribbonview-features-ribbon-controls-qat-block_2-cs
            this.radRibbonView.QuickAccessToolBar = new QuickAccessToolBar();
            // << radribbonview-features-ribbon-controls-qat-block_2-cs

            // >> radribbonview-features-ribbon-controls-qat-block_6-cs
            radRibbonView.QuickAccessToolBarPosition = QuickAccessToolBarPosition.BelowRibbon;
            // << radribbonview-features-ribbon-controls-qat-block_6-cs

            // >> radribbonview-features-ribbon-controls-qat-block_9-cs
            radRibbonView.QuickAccessToolBarPosition = QuickAccessToolBarPosition.NotHosted;
            // << radribbonview-features-ribbon-controls-qat-block_9-cs
        }



        // >> radribbonview-features-ribbon-controls-qat-block_12-cs
        private void radRibbonView_ToolBarPositionChanged(object sender, RadRoutedEventArgs e)
        {
            RadRibbonView ribbonView = sender as RadRibbonView;
            QuickAccessToolBarPosition newPosition = ribbonView.QuickAccessToolBarPosition;
            // Do some logic here.
        }
        // << radribbonview-features-ribbon-controls-qat-block_12-cs

    }
}