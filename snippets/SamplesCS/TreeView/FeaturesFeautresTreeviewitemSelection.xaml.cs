using Telerik.Windows.Controls;
using System.Windows;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Telerik.Windows;
using System.Windows.Controls;

namespace WpfApplication.SamplesCS.TreeView
{
    public partial class FeaturesFeautresTreeviewitemSelection : Window
    {
        private MyViewModel myViewModel;

        public FeaturesFeautresTreeviewitemSelection()
        {
            this.InitializeComponent();
        }

        private void SelectItemMethod()
        {
            // >> radtreeview-features-feautres-treeviewitem-selection-block_2-cs
            radTreeViewItem.IsSelected = true;
            // << radtreeview-features-feautres-treeviewitem-selection-block_2-cs
        }

        private void AddSelectedItemMethod()
        {
            // >> radtreeview-features-feautres-treeviewitem-selection-block_4-cs
            radTreeView.SelectedItems.Add(radTreeViewItem);
            // << radtreeview-features-feautres-treeviewitem-selection-block_4-cs
        }

        private void AddSelectedViewModelMethod()
        {
            // >> radtreeview-features-feautres-treeviewitem-selection-block_6-cs
            radTreeView.SelectedItems.Add(myViewModel);
            // << radtreeview-features-feautres-treeviewitem-selection-block_6-cs
        }

        // >> radtreeview-features-feautres-treeviewitem-selection-block_9-cs
        private void ChangeSelectionMode()
        {
            radTreeView.SelectionMode = SelectionMode.Multiple;
        }
        // << radtreeview-features-feautres-treeviewitem-selection-block_9-cs

        // >> radtreeview-features-feautres-treeviewitem-selection-block_12-cs
        private void radTreeView_Selected(object sender, RadRoutedEventArgs e)
        {
            (e.Source as RadTreeViewItem).FontSize = 14;
        }
        // << radtreeview-features-feautres-treeviewitem-selection-block_12-cs

        // >> radtreeview-features-feautres-treeviewitem-selection-block_14-cs
        private void radTreeView_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // Get a reference to the treeview
            Telerik.Windows.Controls.RadTreeView treeView = sender as Telerik.Windows.Controls.RadTreeView;

            // Get the currently selected items
            ObservableCollection<Object> selectedItems = treeView.SelectedItems;
            // Get the newly added items to the collection
            IList addedItems = e.AddedItems;
            // Get the removed items from the collection
            IList removedItems = e.RemovedItems;
        }
        // << radtreeview-features-feautres-treeviewitem-selection-block_14-cs

        // >> radtreeview-features-feautres-treeviewitem-selection-block_16-cs
        private class MyViewModel
        {
            public string Title { get; set; }
            public string Price { get; set; }
            public IList<MyViewModel> Children { get; set; }
        }
        // << radtreeview-features-feautres-treeviewitem-selection-block_16-cs


        private void radTreeView_PreviewSelected(object sender, RadRoutedEventArgs e)
        {

        }

        private void radTreeView_PreviewUnselected(object sender, RadRoutedEventArgs e)
        {

        }

        private void radTreeView_Unselected(object sender, RadRoutedEventArgs e)
        {

        }

        private void radTreeView_PreviewSelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }
    }
}