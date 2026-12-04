using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.RibbonView
{
    public partial class FeaturesKeyboardSupport : Window
    {
        public FeaturesKeyboardSupport()
        {
            this.InitializeComponent();
        }

        // >> radribbonview-features-keyboard-support-block_5-cs
        private void KeyTipActivation_Activated(object sender, Telerik.Windows.RadRoutedEventArgs e)
        {
            MessageBox.Show("The key tip of the " + (e.OriginalSource as RadRibbonButton).Text.ToString() + "was activated.");
        }
        private void HomeButton1_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show((sender as RadRibbonButton).Text.ToString() + "was clicked.");
        }
        // << radribbonview-features-keyboard-support-block_5-cs

    }
}