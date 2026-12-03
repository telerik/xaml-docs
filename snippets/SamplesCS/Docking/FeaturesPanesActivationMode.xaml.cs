using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.Docking
{
    public partial class FeaturesPanesActivationMode : Window
    {
        public FeaturesPanesActivationMode()
        {
            this.InitializeComponent();
        }

        // >> raddocking-features-panes-activation-mode-example_2_activate_panes-cs
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            this.Pane3.IsActive = true;
        }
        // << raddocking-features-panes-activation-mode-example_2_activate_panes-cs
    }
}