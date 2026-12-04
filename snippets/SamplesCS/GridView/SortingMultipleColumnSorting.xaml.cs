using System.Windows;
using System.Windows.Input;
using Telerik.Windows.Controls;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class SortingMultipleColumnSorting : Window
    {
        private RadGridView gridView;

        public SortingMultipleColumnSorting()
        {
            this.InitializeComponent();

            // >> radgridview-sorting-multiple-column-sorting-setting_multiple_modifier_keys_to_the_multiplecolumnsortmodifiers_property-cs
            this.gridView.MultipleColumnSortModifiers = ModifierKeys.Control | ModifierKeys.Shift;
            // << radgridview-sorting-multiple-column-sorting-setting_multiple_modifier_keys_to_the_multiplecolumnsortmodifiers_property-cs
        }


    }
}