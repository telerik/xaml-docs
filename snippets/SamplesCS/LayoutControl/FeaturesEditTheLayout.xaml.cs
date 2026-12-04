using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.LayoutControl
{
    public partial class FeaturesEditTheLayout : Window
    {
        public FeaturesEditTheLayout()
        {
            this.InitializeComponent();
        }

        public void SetIsInEditMode()
        {
            // >> radlayoutcontrol-features-edit-the-layout-example_2_setting_isineditmode_in_code-cs
            this.layoutControl.IsInEditMode = true;
            // << radlayoutcontrol-features-edit-the-layout-example_2_setting_isineditmode_in_code-cs
        }
    }
}