using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class HowToAddNewRowReadOnlyGrid : Window
    {
        private RadGridView myGridView;
        public HowToAddNewRowReadOnlyGrid()
        {
            this.InitializeComponent();
        }

        // >> radgridview-how-to-add-new-row-read-only-grid-example_1_inser_new_row_in_readonly_radgridview-cs
        private void Button1_Click(object sender, RoutedEventArgs e)
        {
            var item = new Club() { Name = "New Club" };
            this.myGridView.Items.AddNewItem(item);
            this.myGridView.SelectedItem = item; // select the new row if required
        }
        // << radgridview-how-to-add-new-row-read-only-grid-example_1_inser_new_row_in_readonly_radgridview-cs
    }
}