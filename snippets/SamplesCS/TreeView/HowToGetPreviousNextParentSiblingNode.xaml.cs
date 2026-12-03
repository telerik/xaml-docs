using Telerik.Windows.Controls;
using System.Windows;
using System.Collections.ObjectModel;
using System;
using System.Windows.Controls;

namespace WpfApplication.SamplesCS.TreeView
{
    public partial class HowToGetPreviousNextParentSiblingNode : Window
    {
        public HowToGetPreviousNextParentSiblingNode()
        {
            this.InitializeComponent();
        }

        // >> radtreeview-how-to-get-previous-next-parent-sibling-node-block_3-cs
        private void radTreeView_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // Get a reference to the treeview
            Telerik.Windows.Controls.RadTreeView treeView = sender as Telerik.Windows.Controls.RadTreeView;
            // Get the currently selected items
            ObservableCollection<Object> selectedItems = treeView.SelectedItems;
            RadTreeViewItem item = selectedItems[0] as RadTreeViewItem;
        }
        // << radtreeview-how-to-get-previous-next-parent-sibling-node-block_3-cs

        // >> radtreeview-how-to-get-previous-next-parent-sibling-node-block_5-cs
        private void radTreeView_SelectionChanged2(object sender, SelectionChangedEventArgs e)
        {
            // Get a reference to the treeview
            Telerik.Windows.Controls.RadTreeView treeView = sender as Telerik.Windows.Controls.RadTreeView;
            // Get the currently selected items
            ObservableCollection<Object> selectedItems = treeView.SelectedItems;
            RadTreeViewItem item = selectedItems[0] as RadTreeViewItem;

            // Get the previous item and the previous sibling item
            RadTreeViewItem previousItem = item.PreviousItem;
            RadTreeViewItem previousSiblingItem = item.PreviousSiblingItem;
        }
        // << radtreeview-how-to-get-previous-next-parent-sibling-node-block_5-cs

        // >> radtreeview-how-to-get-previous-next-parent-sibling-node-block_7-cs
        private void radTreeView_SelectionChanged3(object sender, SelectionChangedEventArgs e)
        {
            // Get a reference to the treeview
            Telerik.Windows.Controls.RadTreeView treeView = sender as Telerik.Windows.Controls.RadTreeView;
            // Get the currently selected items
            ObservableCollection<Object> selectedItems = treeView.SelectedItems;
            RadTreeViewItem item = selectedItems[0] as RadTreeViewItem;
            // Get the previous item and the previous sibling item
            RadTreeViewItem previousItem = item.PreviousItem;
            RadTreeViewItem previousSiblingItem = item.PreviousSiblingItem;

            // Get the next item and the next sibling item
            RadTreeViewItem nextItem = item.NextItem;
            RadTreeViewItem nextSiblingItem = item.NextSiblingItem;
        }
        // << radtreeview-how-to-get-previous-next-parent-sibling-node-block_7-cs

        // >> radtreeview-how-to-get-previous-next-parent-sibling-node-block_9-cs
        private void radTreeView_SelectionChanged4(object sender, SelectionChangedEventArgs e)
        {
            // Get a reference to the treeview
            Telerik.Windows.Controls.RadTreeView treeView = sender as Telerik.Windows.Controls.RadTreeView;
            // Get the currently selected items
            ObservableCollection<Object> selectedItems = treeView.SelectedItems;
            RadTreeViewItem item = selectedItems[0] as RadTreeViewItem;
            // Get the previous item and the previous sibling item
            RadTreeViewItem previousItem = item.PreviousItem;
            RadTreeViewItem previousSiblingItem = item.PreviousSiblingItem;

            // Get the next item and the next sibling item
            RadTreeViewItem nextItem = item.NextItem;
            RadTreeViewItem nextSiblingItem = item.NextSiblingItem;

            // Get the parent item and the root item
            RadTreeViewItem parentItem = item.ParentItem;
            RadTreeViewItem rootItem = item.RootItem;
        }
        // << radtreeview-how-to-get-previous-next-parent-sibling-node-block_9-cs

    }
}