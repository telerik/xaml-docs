Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Collections.Generic

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class ManagingDataHowToEditItemOutsideGridview
        Inherits Window
        Private Clubs As List(Of Club)
        Private gridView As RadGridView

        Public Sub New()
            Me.InitializeComponent()

            ' >> radgridview-managing-data-how-to-edit-item-outside-gridview-example_1_replace_an_item_in_the_collection_bound_to_the_radgridview-vb
            Dim newClub = New Club("New Club")

            ' In the context of this example this.Clubs is a collection of Club objects, which is bound to the ItemsSource of the RadGridView
            Clubs(0) = newClub
            ' << radgridview-managing-data-how-to-edit-item-outside-gridview-example_1_replace_an_item_in_the_collection_bound_to_the_radgridview-vb

            ' >> radgridview-managing-data-how-to-edit-item-outside-gridview-example_2_utilize_the_edititem_and_commitedit_methods_of_the_items_collection-vb
            Dim selectedItem As Club = TryCast(gridView.SelectedItem, Club)
            gridView.Items.EditItem(selectedItem)

            selectedItem.Name = "New Name"
            gridView.Items.CommitEdit()
            ' << radgridview-managing-data-how-to-edit-item-outside-gridview-example_2_utilize_the_edititem_and_commitedit_methods_of_the_items_collection-vb
        End Sub
    End Class
End Namespace
