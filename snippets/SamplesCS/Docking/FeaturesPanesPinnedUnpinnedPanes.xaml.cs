using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.Docking
{
    public partial class FeaturesPanesPinnedUnpinnedPanes : Window
    {
        public FeaturesPanesPinnedUnpinnedPanes()
        {
            this.InitializeComponent();
        }

        private void SetIsPinned()
        {
            // >> raddocking-features-panes-pinned-unpinned-panes-example_1_set_the_ispinned_property_on_a_pane-cs
            radPane.IsPinned = true;
            // << raddocking-features-panes-pinned-unpinned-panes-example_1_set_the_ispinned_property_on_a_pane-cs
        }

        private void DisablePinning()
        {
            // >> raddocking-features-panes-pinned-unpinned-panes-example_2_disable_pinning_of_panes_via_the_canuserpin_property-cs
            radPane.CanUserPin = false;
            // << raddocking-features-panes-pinned-unpinned-panes-example_2_disable_pinning_of_panes_via_the_canuserpin_property-cs
        }
    }
}