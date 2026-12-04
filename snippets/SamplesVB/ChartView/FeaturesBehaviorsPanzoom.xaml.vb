Imports System.Windows
Imports System.Windows.Input
Imports Telerik.Windows.Controls
Imports Telerik.Windows.Controls.ChartView

Namespace WpfApplication.SamplesCS.ChartView
    Public Partial Class FeaturesBehaviorsPanzoom
        Inherits Window
        Private panAndZoomBehavior As ChartPanAndZoomBehavior
        Public Sub New()
            Me.InitializeComponent()
            ' >> radchartview-features-behaviors-panzoom-example_5_setting_the_left_ctrl_key_mouse_right_button_down_as_a_combination_that_activates_the_zooming-vb
            Dim keyCombo = New ChartKeyCombination()
            keyCombo.Keys.Add(Key.LeftCtrl)
            keyCombo.MouseButtons.Add(MouseButton.Right)

            panAndZoomBehavior.DragToZoomKeyCombinations.Add(keyCombo)
            ' << radchartview-features-behaviors-panzoom-example_5_setting_the_left_ctrl_key_mouse_right_button_down_as_a_combination_that_activates_the_zooming-vb

            ' >> radchartview-features-behaviors-panzoom-example_6_setting_the_mouse_right_button_down_as_a_trigger_that_activates_the_panning-vb
            keyCombo.MouseButtons.Add(MouseButton.Right)

            panAndZoomBehavior.DragToPanKeyCombinations.Add(keyCombo)
            ' << radchartview-features-behaviors-panzoom-example_6_setting_the_mouse_right_button_down_as_a_trigger_that_activates_the_panning-vb

            ' >> radchartview-features-behaviors-panzoom-example_7_canceling_drag_to_zoom-vb
            panAndZoomBehavior.CancelDragToZoom()
            ' << radchartview-features-behaviors-panzoom-example_7_canceling_drag_to_zoom-vb
        End Sub



        ' >> radchartview-features-behaviors-panzoom-example_9_setting_pan_offset_in_code-vb
        Private Sub RadCartesianChart_Loaded(sender As Object, e As RoutedEventArgs)
            Dim chart = CType(sender, RadCartesianChart)
            chart.PanOffset = New Point(-500, 0)
        End Sub
        ' << radchartview-features-behaviors-panzoom-example_9_setting_pan_offset_in_code-vb
    End Class
End Namespace
