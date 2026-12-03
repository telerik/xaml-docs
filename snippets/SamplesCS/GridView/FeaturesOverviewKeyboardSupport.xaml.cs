using Telerik.Windows.Controls;
using System.Windows;
using System.Windows.Input;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class FeaturesOverviewKeyboardSupport : Window
    {
        public FeaturesOverviewKeyboardSupport()
        {
            this.InitializeComponent();
        }

        // >> radgridview-features-overview-keyboard-support-implementation_of_keyup_and_keydown_events-cs
        private void radGridView_KeyDown(object sender, KeyEventArgs e)
        {
            MessageBox.Show("The pressed key is: " + e.Key.ToString());
        }
        private void radGridView_KeyUp(object sender, KeyEventArgs e)
        {
            MessageBox.Show("The released key is: " + e.Key.ToString());
        }
        // << radgridview-features-overview-keyboard-support-implementation_of_keyup_and_keydown_events-cs
    }
}