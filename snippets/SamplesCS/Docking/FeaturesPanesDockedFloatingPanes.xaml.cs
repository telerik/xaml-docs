using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.Docking
{
    public partial class FeaturesPanesDockedFloatingPanes : Window
    {
        public FeaturesPanesDockedFloatingPanes()
        {
            this.InitializeComponent();
        }

        private void MoveRadPaneToOtherGroup()
        {
            // >> raddocking-features-panes-docked-floating-panes-example_2_remove_radpane_from_radpanegroup-cs
            radPane.RemoveFromParent();
            radPaneGroup.Items.Add(radPane);
            // << raddocking-features-panes-docked-floating-panes-example_2_remove_radpane_from_radpanegroup-cs
        }

        private void MakeFloatingDockable()
        {
            // >> raddocking-features-panes-docked-floating-panes-example_5_make_a_radpane_floatingdockable-cs
            radPane.MakeFloatingDockable();
            // << raddocking-features-panes-docked-floating-panes-example_5_make_a_radpane_floatingdockable-cs
        }

        private void DisableFloating()
        {
            // >> raddocking-features-panes-docked-floating-panes-example_6_disable_the_floating_of_a_radpane-cs
            radPane.CanFloat = false;
            // << raddocking-features-panes-docked-floating-panes-example_6_disable_the_floating_of_a_radpane-cs
        }
    }
}