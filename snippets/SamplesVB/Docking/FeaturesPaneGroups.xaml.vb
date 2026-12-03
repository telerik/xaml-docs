Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.Docking
    Public Partial Class FeaturesPaneGroups
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> raddocking-features-pane-groups-example_2_adding_panes_to_a_radpanegroup-vb
        Private Sub GroupPanes()
            Dim pane3 As RadPane = New RadPane()
            pane3.Header = "Properties"
            Me.Group1.Items.Add(pane3)
        End Sub
        ' << raddocking-features-pane-groups-example_2_adding_panes_to_a_radpanegroup-vb

        ' >> raddocking-features-pane-groups-example_5_hiding_all_group_panes-vb
        Private Sub HideAllPanes()
            Me.Group1.HideAllPanes()
        End Sub
        ' << raddocking-features-pane-groups-example_5_hiding_all_group_panes-vb

        ' >> raddocking-features-pane-groups-example_6_show_all_group_panes-vb
        Private Sub ShowAllPanes()
            Me.Group1.ShowAllPanes()
        End Sub
        ' << raddocking-features-pane-groups-example_6_show_all_group_panes-vb

        ' >> raddocking-features-pane-groups-example_7_pin_all_group_panes-vb
        Private Sub PinAllPanes()
            Me.Group1.PinAllPanes()
        End Sub
        ' << raddocking-features-pane-groups-example_7_pin_all_group_panes-vb

        ' >> raddocking-features-pane-groups-example_7_unpin_all_group_panes-vb
        Private Sub UnpinAllPanes()
            Me.Group1.UnpinAllPanes()
        End Sub
        ' << raddocking-features-pane-groups-example_7_unpin_all_group_panes-vb

        Private Sub PersistPanesContent()
            ' >> raddocking-features-pane-groups-example_8_persist_panes_content-vb
            Me.Group1.IsContentPreserved = True
            ' << raddocking-features-pane-groups-example_8_persist_panes_content-vb
        End Sub
    End Class

    Public Class FeaturesPaneGroupsRemovePaneExample3
        Private Group1 As RadPaneGroup = New RadPaneGroup()

        ' >> raddocking-features-pane-groups-example_3_removing_panes_from_a_radpanegroup-vb
        Private Sub RemovePane(paneToRemove As RadPane)
            Group1.Items.Remove(paneToRemove)
        End Sub
        ' << raddocking-features-pane-groups-example_3_removing_panes_from_a_radpanegroup-vb
    End Class

    Public Class FeaturesPaneGroupsRemovePaneExample4
        ' >> raddocking-features-pane-groups-example_4_removing_panes_from_a_radpanegroup_through_the_removefromparent_method-vb
        Private Sub RemovePane(paneToRemove As RadPane)
            paneToRemove.RemoveFromParent()
        End Sub
        ' << raddocking-features-pane-groups-example_4_removing_panes_from_a_radpanegroup_through_the_removefromparent_method-vb
    End Class
End Namespace
