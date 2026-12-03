using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows;

namespace WpfApplication.SamplesCS.RibbonView
{
    public partial class FeaturesRibbonControlsApplicationmenu : Window
    {
        public FeaturesRibbonControlsApplicationmenu()
        {
            this.InitializeComponent();
            // >> radribbonview-features-ribbon-controls-applicationmenu-block_2-cs
            this.radRibbonView.ApplicationMenu = new ApplicationMenu();
            // << radribbonview-features-ribbon-controls-applicationmenu-block_2-cs
        }



        // >> radribbonview-features-ribbon-controls-applicationmenu-block_8-cs
        private void RadRibbonView_ApplicationButtonDoubleClick(object sender, RadRoutedEventArgs e)
        {
            RadRibbonView ribbonView = sender as RadRibbonView;
            // Do some custom logic here.
        }
        // << radribbonview-features-ribbon-controls-applicationmenu-block_8-cs
        private void RibbonApplicationMenuItem_Hover(object sender, RadRoutedEventArgs e)
        {

        }
    }
}