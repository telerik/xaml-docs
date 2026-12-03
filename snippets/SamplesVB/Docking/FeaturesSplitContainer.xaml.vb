Imports System.Windows
Imports System.Windows.Controls

Namespace WpfApplication.SamplesCS.Docking
    Public Partial Class FeaturesSplitContainer
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> raddocking-features-split-container-example_3_setting_orientation_to_vertical_in_code_behind-vb
        Private Sub SetOrientationToVertical()
            Me.radSplitContainer.Orientation = Orientation.Vertical
        End Sub
        ' << raddocking-features-split-container-example_3_setting_orientation_to_vertical_in_code_behind-vb

        ' >> raddocking-features-split-container-example_9_setting_initialposition_in_code_behind-vb
        Private Sub SetInitialPositionToLeft()
            Me.radSplitContainer.InitialPosition = Telerik.Windows.Controls.Docking.DockState.DockedLeft
        End Sub
        ' << raddocking-features-split-container-example_9_setting_initialposition_in_code_behind-vb
    End Class
End Namespace
