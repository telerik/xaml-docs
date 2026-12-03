using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.TabControl
{
    public partial class FeaturesKeyboardSupport : Window
    {
        public FeaturesKeyboardSupport()
        {
            this.InitializeComponent();
        }

        // >> radtabcontrol-features-keyboard-support-block_2-cs
        private void tabControl_KeyDown(System.Object sender, System.Windows.Input.KeyEventArgs e)
        {
            MessageBox.Show("The pressed key is: " + e.Key.ToString());
        }
        private void tabControl_KeyUp(System.Object sender, System.Windows.Input.KeyEventArgs e)
        {
            MessageBox.Show("The released key is: " + e.Key.ToString());
        }
        // << radtabcontrol-features-keyboard-support-block_2-cs

    }
}