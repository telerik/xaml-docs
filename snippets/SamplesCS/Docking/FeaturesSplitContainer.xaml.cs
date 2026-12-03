using Telerik.Windows.Controls;
using System.Windows;
using System.Windows.Controls;

namespace WpfApplication.SamplesCS.Docking
{
    public partial class FeaturesSplitContainer : Window
    {
        public FeaturesSplitContainer()
        {
            this.InitializeComponent();
        }

        // >> raddocking-features-split-container-example_3_setting_orientation_to_vertical_in_code_behind-cs
        private void SetOrientationToVertical()
        {
            radSplitContainer.Orientation = Orientation.Vertical;
        }
        // << raddocking-features-split-container-example_3_setting_orientation_to_vertical_in_code_behind-cs

        // >> raddocking-features-split-container-example_9_setting_initialposition_in_code_behind-cs
        private void SetInitialPositionToLeft()
        {
            radSplitContainer.InitialPosition = Telerik.Windows.Controls.Docking.DockState.DockedLeft;
        }
        // << raddocking-features-split-container-example_9_setting_initialposition_in_code_behind-cs
    }
}