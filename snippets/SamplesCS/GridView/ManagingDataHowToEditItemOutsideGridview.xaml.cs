using Telerik.Windows.Controls;
using System.Windows;
using System.Collections.Generic;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class ManagingDataHowToEditItemOutsideGridview : Window
    {
        private List<Club> Clubs;
        private RadGridView gridView;

        public ManagingDataHowToEditItemOutsideGridview()
        {
            this.InitializeComponent();

            // >> radgridview-managing-data-how-to-edit-item-outside-gridview-example_1_replace_an_item_in_the_collection_bound_to_the_radgridview-cs
            var newClub = new Club("New Club");

            // In the context of this example this.Clubs is a collection of Club objects, which is bound to the ItemsSource of the RadGridView
            this.Clubs[0] = newClub;
            // << radgridview-managing-data-how-to-edit-item-outside-gridview-example_1_replace_an_item_in_the_collection_bound_to_the_radgridview-cs

            // >> radgridview-managing-data-how-to-edit-item-outside-gridview-example_2_utilize_the_edititem_and_commitedit_methods_of_the_items_collection-cs
            Club selectedItem = this.gridView.SelectedItem as Club;
            this.gridView.Items.EditItem(selectedItem);

            selectedItem.Name = "New Name";
            this.gridView.Items.CommitEdit();
            // << radgridview-managing-data-how-to-edit-item-outside-gridview-example_2_utilize_the_edititem_and_commitedit_methods_of_the_items_collection-cs
        }
    }
}