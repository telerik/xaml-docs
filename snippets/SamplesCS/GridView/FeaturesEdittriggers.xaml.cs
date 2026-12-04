using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Controls.GridView;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class FeaturesEdittriggers : Window
    {
        private RadGridView gridView;

        public FeaturesEdittriggers()
        {
            this.InitializeComponent();

            // >> radgridview-features-edittriggers-setting_the_edittriggers_property_to_multiple_values_in_code-cs
            this.gridView.EditTriggers = GridViewEditTriggers.CellClick | GridViewEditTriggers.F2;
            // << radgridview-features-edittriggers-setting_the_edittriggers_property_to_multiple_values_in_code-cs
        }


    }
}