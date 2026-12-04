Imports Telerik.Windows.Controls
Imports Telerik.Windows.Controls.ChartView
Imports System.Windows
Imports System.Windows.Input

Namespace WpfApplication.SamplesCS.ChartView3D
    Public Partial Class FeaturesBehaviorsCamerabehavior
        Inherits Window
        Private chart3D As RadCartesianChart3D
        Private chart3DCameraBehavior As Chart3DCameraBehavior
        Public Sub New()
            Me.InitializeComponent()
            ' >> radchartview3d-features-behaviors-camerabehavior-example_3_defining_drag_to_rotate_key_combination-vb
            Dim keyCombination As ChartKeyCombination = New ChartKeyCombination()
            keyCombination.Keys.Add(Key.LeftCtrl)
            keyCombination.MouseButtons.Add(MouseButton.Right)
            chart3DCameraBehavior.DragToRotateKeyCombinations.Add(keyCombination)
            ' << radchartview3d-features-behaviors-camerabehavior-example_3_defining_drag_to_rotate_key_combination-vb

            ' >> radchartview3d-features-behaviors-camerabehavior-example_6_defining_field_of_view_modifier_key-vb
            chart3DCameraBehavior.FieldOfViewModifierKeys.Add(Key.F)
            ' << radchartview3d-features-behaviors-camerabehavior-example_6_defining_field_of_view_modifier_key-vb

            ' >> radchartview3d-features-behaviors-camerabehavior-example_9_disabling_the_automatic_rotation_of_a_light_in_code-vb
            Chart3DCameraBehavior.SetIsRotationEnabled(chart3D.Lights(0), False)
            ' << radchartview3d-features-behaviors-camerabehavior-example_9_disabling_the_automatic_rotation_of_a_light_in_code-vb
        End Sub


    End Class
End Namespace
