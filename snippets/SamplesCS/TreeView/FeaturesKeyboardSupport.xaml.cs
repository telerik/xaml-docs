using Telerik.Windows.Controls;
using System.Windows;
using System.Windows.Input;

namespace WpfApplication.SamplesCS.TreeView
{
    public partial class FeaturesKeyboardSupport : Window
    {
        public FeaturesKeyboardSupport()
        {
            this.InitializeComponent();
        }

        // >> radtreeview-features-keyboard-support-block_2-cs
        private void radTreeView_KeyDown(object sender, KeyEventArgs e)
        {
            MessageBox.Show("The pressed key is: " + e.Key.ToString());
        }
        private void radTreeView_KeyUp(object sender, KeyEventArgs e)
        {
            MessageBox.Show("The released key is: " + e.Key.ToString());
        }
        // << radtreeview-features-keyboard-support-block_2-cs

    }
}