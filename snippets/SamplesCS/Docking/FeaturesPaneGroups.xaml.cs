using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.Docking
{
    public partial class FeaturesPaneGroups : Window
    {
        public FeaturesPaneGroups()
        {
            this.InitializeComponent();
        }

        // >> raddocking-features-pane-groups-example_2_adding_panes_to_a_radpanegroup-cs
        private void GroupPanes()
        {
            Telerik.Windows.Controls.RadPane pane3 = new Telerik.Windows.Controls.RadPane();
            pane3.Header = "Properties";
            Group1.Items.Add(pane3);
        }
        // << raddocking-features-pane-groups-example_2_adding_panes_to_a_radpanegroup-cs

        // >> raddocking-features-pane-groups-example_5_hiding_all_group_panes-cs
        private void HideAllPanes()
        {
            Group1.HideAllPanes();
        }
        // << raddocking-features-pane-groups-example_5_hiding_all_group_panes-cs

        // >> raddocking-features-pane-groups-example_6_show_all_group_panes-cs
        private void ShowAllPanes()
        {
            Group1.ShowAllPanes();
        }
        // << raddocking-features-pane-groups-example_6_show_all_group_panes-cs

        // >> raddocking-features-pane-groups-example_7_pin_all_group_panes-cs
        private void PinAllPanes()
        {
            Group1.PinAllPanes();
        }
        // << raddocking-features-pane-groups-example_7_pin_all_group_panes-cs

        // >> raddocking-features-pane-groups-example_7_unpin_all_group_panes-cs
        private void UnpinAllPanes()
        {
            Group1.UnpinAllPanes();
        }
        // << raddocking-features-pane-groups-example_7_unpin_all_group_panes-cs

        private void PersistPanesContent()
        {
            // >> raddocking-features-pane-groups-example_8_persist_panes_content-cs
            Group1.IsContentPreserved = true;
            // << raddocking-features-pane-groups-example_8_persist_panes_content-cs
        }
    }

    public class FeaturesPaneGroupsRemovePaneExample3
    {
        private RadPaneGroup Group1 = new RadPaneGroup();

        // >> raddocking-features-pane-groups-example_3_removing_panes_from_a_radpanegroup-cs
        private void RemovePane(RadPane paneToRemove)
        {
            Group1.Items.Remove(paneToRemove);
        }
        // << raddocking-features-pane-groups-example_3_removing_panes_from_a_radpanegroup-cs
    }

    public class FeaturesPaneGroupsRemovePaneExample4
    {
        // >> raddocking-features-pane-groups-example_4_removing_panes_from_a_radpanegroup_through_the_removefromparent_method-cs
        private void RemovePane(RadPane paneToRemove)
        {
            paneToRemove.RemoveFromParent();
        }
        // << raddocking-features-pane-groups-example_4_removing_panes_from_a_radpanegroup_through_the_removefromparent_method-cs
    }
}