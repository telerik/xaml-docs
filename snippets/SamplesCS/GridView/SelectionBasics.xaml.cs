using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class SelectionBasics : Window
    {
        public SelectionBasics()
        {
            this.InitializeComponent();
            // >> radgridview-selection-basics-example_1_set_the_canuserselect_property_in_code_behind-cs
            this.radGridView.CanUserSelect = false;
            // << radgridview-selection-basics-example_1_set_the_canuserselect_property_in_code_behind-cs
        }        
    }
}