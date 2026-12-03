using Telerik.Windows.Controls;
using Telerik.Windows.Controls.ChartView;
using System.Windows;
using System.Windows.Input;

namespace WpfApplication.SamplesCS.ChartView3D
{
    public partial class FeaturesBehaviorsCamerabehavior : Window
    {
        RadCartesianChart3D chart3D;
        Chart3DCameraBehavior chart3DCameraBehavior;
        public FeaturesBehaviorsCamerabehavior()
        {
            this.InitializeComponent();
            // >> radchartview3d-features-behaviors-camerabehavior-example_3_defining_drag_to_rotate_key_combination-cs
            ChartKeyCombination keyCombination = new ChartKeyCombination();
            keyCombination.Keys.Add(Key.LeftCtrl);
            keyCombination.MouseButtons.Add(MouseButton.Right);
            chart3DCameraBehavior.DragToRotateKeyCombinations.Add(keyCombination);
            // << radchartview3d-features-behaviors-camerabehavior-example_3_defining_drag_to_rotate_key_combination-cs

            // >> radchartview3d-features-behaviors-camerabehavior-example_6_defining_field_of_view_modifier_key-cs
            chart3DCameraBehavior.FieldOfViewModifierKeys.Add(Key.F);
            // << radchartview3d-features-behaviors-camerabehavior-example_6_defining_field_of_view_modifier_key-cs

            // >> radchartview3d-features-behaviors-camerabehavior-example_9_disabling_the_automatic_rotation_of_a_light_in_code-cs
            Chart3DCameraBehavior.SetIsRotationEnabled(chart3D.Lights[0], false);
            // << radchartview3d-features-behaviors-camerabehavior-example_9_disabling_the_automatic_rotation_of_a_light_in_code-cs
        }


    }
}