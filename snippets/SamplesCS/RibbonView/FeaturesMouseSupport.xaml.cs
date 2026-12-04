using System.Windows;
using System.Windows.Input;
using Telerik.Windows.Controls;

namespace WpfApplication.SamplesCS.RibbonView
{
    public partial class FeaturesMouseSupport : Window
    {
        public FeaturesMouseSupport()
        {
            this.InitializeComponent();
            // >> radribbonview-features-mouse-support-block_2-cs
            this.radRibbonView.MouseWheel += new MouseWheelEventHandler(radRibbonView_MouseWheel);
            // << radribbonview-features-mouse-support-block_2-cs
        }



        // >> radribbonview-features-mouse-support-block_4-cs
        private void radRibbonView_MouseWheel(object sender, MouseWheelEventArgs e)
        {
            MessageBox.Show("The mouse wheel has changed: " + e.Delta);
        }
        // << radribbonview-features-mouse-support-block_4-cs

    }
}