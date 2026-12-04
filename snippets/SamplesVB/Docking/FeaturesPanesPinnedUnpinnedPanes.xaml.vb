Imports System.Windows

Namespace WpfApplication.SamplesCS.Docking
    Public Partial Class FeaturesPanesPinnedUnpinnedPanes
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub SetIsPinned()
            ' >> raddocking-features-panes-pinned-unpinned-panes-example_1_set_the_ispinned_property_on_a_pane-vb
            Me.radPane.IsPinned = True
            ' << raddocking-features-panes-pinned-unpinned-panes-example_1_set_the_ispinned_property_on_a_pane-vb
        End Sub

        Private Sub DisablePinning()
            ' >> raddocking-features-panes-pinned-unpinned-panes-example_2_disable_pinning_of_panes_via_the_canuserpin_property-vb
            Me.radPane.CanUserPin = False
            ' << raddocking-features-panes-pinned-unpinned-panes-example_2_disable_pinning_of_panes_via_the_canuserpin_property-vb
        End Sub
    End Class
End Namespace
