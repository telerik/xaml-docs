using Telerik.Windows.Controls;
using System.Windows;
using System;
using System.Collections.ObjectModel;

namespace WpfApplication.SamplesCS.TreeView
{
    public partial class FeaturesDragdropDragDropLegacy : Window
    {
        public FeaturesDragdropDragDropLegacy()
        {
            this.InitializeComponent();
        }

        // >> radtreeview-features-dragdrop-drag-drop-legacy-block_2-cs
        private void radTreeView_PreviewDragEnded(object sender, RadTreeViewDragEndedEventArgs e)
        {
            e.Handled = true;
        }
        // << radtreeview-features-dragdrop-drag-drop-legacy-block_2-cs

        // >> radtreeview-features-dragdrop-drag-drop-legacy-block_4-cs
        private void radTreeView_DragStarted(object sender, RadTreeViewDragEventArgs e)
        {
            Collection<Object> draggedItems = e.DraggedItems;
        }
        // << radtreeview-features-dragdrop-drag-drop-legacy-block_4-cs

        // >> radtreeview-features-dragdrop-drag-drop-legacy-block_6-cs
        private void radTreeView_DragEnded(object sender, RadTreeViewDragEndedEventArgs e)
        {
            // Get the dragged items.
            Collection<Object> draggedItems = e.DraggedItems;
            // Get the drop position.
            DropPosition dropPosition = e.DropPosition;
            switch (dropPosition)
            {
                case DropPosition.After:
                    MessageBox.Show("After");
                    break;
                case DropPosition.Before:
                    MessageBox.Show("Before");
                    break;
                case DropPosition.Inside:
                    MessageBox.Show("Inside");
                    break;
            }
            // Get is canceled
            bool isCanceled = e.IsCanceled;
            // Target drop item
            RadTreeViewItem targetDropItem = e.TargetDropItem;
            if (targetDropItem.Header.ToString() == "Tennis")
            {
                // Do something
            }
        }
        // << radtreeview-features-dragdrop-drag-drop-legacy-block_6-cs

    }
}

namespace WpfApplication.SamplesCS.TreeView.FeaturesDragdropDragDropLegacyBlock8
{
    using Telerik.Windows.Controls;

    public class DragEndedHandler2
    {
        // >> radtreeview-features-dragdrop-drag-drop-legacy-block_8-cs
        private void radTreeView_DragEnded(object sender, RadTreeViewDragEndedEventArgs e)
        {
            // Target drop item
            RadTreeViewItem targetDropItem = e.TargetDropItem;
            if (targetDropItem != null && targetDropItem.Header.ToString() == "Tennis")
            {
                // Do something
            }
        }
        // << radtreeview-features-dragdrop-drag-drop-legacy-block_8-cs
    }
}