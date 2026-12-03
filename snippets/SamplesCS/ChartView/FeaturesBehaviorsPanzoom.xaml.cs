using System;
using System.Windows;
using System.Windows.Input;
using Telerik.Charting;
using Telerik.Windows.Controls;
using Telerik.Windows.Controls.ChartView;

namespace WpfApplication.SamplesCS.ChartView
{
    public partial class FeaturesBehaviorsPanzoom : Window
    {
        ChartPanAndZoomBehavior panAndZoomBehavior;
        public FeaturesBehaviorsPanzoom()
        {
            this.InitializeComponent();
            // >> radchartview-features-behaviors-panzoom-example_5_setting_the_left_ctrl_key_mouse_right_button_down_as_a_combination_that_activates_the_zooming-cs
            var keyCombo = new ChartKeyCombination();
            keyCombo.Keys.Add(Key.LeftCtrl);
            keyCombo.MouseButtons.Add(MouseButton.Right);

            panAndZoomBehavior.DragToZoomKeyCombinations.Add(keyCombo);
            // << radchartview-features-behaviors-panzoom-example_5_setting_the_left_ctrl_key_mouse_right_button_down_as_a_combination_that_activates_the_zooming-cs

            // >> radchartview-features-behaviors-panzoom-example_6_setting_the_mouse_right_button_down_as_a_trigger_that_activates_the_panning-cs
            keyCombo.MouseButtons.Add(MouseButton.Right);

            panAndZoomBehavior.DragToPanKeyCombinations.Add(keyCombo);
            // << radchartview-features-behaviors-panzoom-example_6_setting_the_mouse_right_button_down_as_a_trigger_that_activates_the_panning-cs

            // >> radchartview-features-behaviors-panzoom-example_7_canceling_drag_to_zoom-cs
            panAndZoomBehavior.CancelDragToZoom();
            // << radchartview-features-behaviors-panzoom-example_7_canceling_drag_to_zoom-cs
        }



        // >> radchartview-features-behaviors-panzoom-example_9_setting_pan_offset_in_code-cs
        private void RadCartesianChart_Loaded(object sender, RoutedEventArgs e)
        {
            var chart = (RadCartesianChart)sender;
            chart.PanOffset = new Point(-500, 0);
        }
        // << radchartview-features-behaviors-panzoom-example_9_setting_pan_offset_in_code-cs
    }
}