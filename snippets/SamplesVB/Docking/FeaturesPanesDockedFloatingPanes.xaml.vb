Imports System.Windows

Namespace WpfApplication.SamplesCS.Docking
    Public Partial Class FeaturesPanesDockedFloatingPanes
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub MoveRadPaneToOtherGroup()
            ' >> raddocking-features-panes-docked-floating-panes-example_2_remove_radpane_from_radpanegroup-vb
            Me.radPane.RemoveFromParent()
            Me.radPaneGroup.Items.Add(Me.radPane)
            ' << raddocking-features-panes-docked-floating-panes-example_2_remove_radpane_from_radpanegroup-vb
        End Sub

        Private Sub MakeFloatingDockable()
            ' >> raddocking-features-panes-docked-floating-panes-example_5_make_a_radpane_floatingdockable-vb
            Me.radPane.MakeFloatingDockable()
            ' << raddocking-features-panes-docked-floating-panes-example_5_make_a_radpane_floatingdockable-vb
        End Sub

        Private Sub DisableFloating()
            ' >> raddocking-features-panes-docked-floating-panes-example_6_disable_the_floating_of_a_radpane-vb
            Me.radPane.CanFloat = False
            ' << raddocking-features-panes-docked-floating-panes-example_6_disable_the_floating_of_a_radpane-vb
        End Sub
    End Class
End Namespace
