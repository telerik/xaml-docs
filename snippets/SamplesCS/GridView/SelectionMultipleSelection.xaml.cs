using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class SelectionMultipleSelection : Window
    {
        public SelectionMultipleSelection()
        {
            this.InitializeComponent();

            // >> radgridview-selection-multiple-selection-example_1_set_selectionmode-cs
            this.radGridView.SelectionMode = System.Windows.Controls.SelectionMode.Extended;
            // << radgridview-selection-multiple-selection-example_1_set_selectionmode-cs

            // >> radgridview-selection-multiple-selection-example_2_use_the_selecteditems_property-cs
            listBoxSelectedItems.ItemsSource = this.radGridView.SelectedItems;
            // << radgridview-selection-multiple-selection-example_2_use_the_selecteditems_property-cs
        }
    }
}