using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.RibbonView
{
    public partial class FeaturesRibbonControlsRibbonBackstage : Window
    {
        public FeaturesRibbonControlsRibbonBackstage()
        {
            this.InitializeComponent();
            // >> radribbonview-features-ribbon-controls-ribbon-backstage-block_3-cs
            this.radRibbonView.Backstage = new RadRibbonBackstage();
            // << radribbonview-features-ribbon-controls-ribbon-backstage-block_3-cs
        }



    }
}