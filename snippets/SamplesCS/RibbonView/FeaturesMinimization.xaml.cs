using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.RibbonView
{
    public partial class FeaturesMinimization : Window
    {
        public FeaturesMinimization()
        {
            this.InitializeComponent();
            // >> radribbonview-features-minimization-block_2-cs
            this.radRibbonView.IsMinimizable = false;
            // << radribbonview-features-minimization-block_2-cs
        }



    }
}