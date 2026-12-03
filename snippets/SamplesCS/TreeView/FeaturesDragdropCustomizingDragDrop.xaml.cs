using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.DragDrop;
using Telerik.Windows.Controls.TreeView;

namespace WpfApplication.SamplesCS.TreeView
{
    public partial class FeaturesDragdropCustomizingDragDrop : Window
    {
        private RadTreeView xTreeView;

        private void OnTreeViewDragOver(object sender, Telerik.Windows.DragDrop.DragEventArgs e)
        {
        }

        public FeaturesDragdropCustomizingDragDrop()
        {
            this.InitializeComponent();
        }

        // >> radtreeview-features-dragdrop-customizing-drag-drop-block_2-cs
        private void DisableDropOnSpecificItem()
        {
            radTreeViewItem.IsDropAllowed = false;
        }
        // << radtreeview-features-dragdrop-customizing-drag-drop-block_2-cs

        // >> radtreeview-features-dragdrop-customizing-drag-drop-block_5-cs
        private void DisableDragPreview()
        {
            radTreeView.IsDragPreviewEnabled = false;
        }
        // << radtreeview-features-dragdrop-customizing-drag-drop-block_5-cs

        // >> radtreeview-features-dragdrop-customizing-drag-drop-block_8-cs
        private void DisableDragTooltip()
        {
            radTreeView.IsDragTooltipEnabled = false;
        }
        // << radtreeview-features-dragdrop-customizing-drag-drop-block_8-cs

        // >> radtreeview-features-dragdrop-customizing-drag-drop-block_11-cs
        private void DisableDropPreviewLine()
        {
            radTreeView.IsDropPreviewLineEnabled = false;
        }
        // << radtreeview-features-dragdrop-customizing-drag-drop-block_11-cs

        private void WireUpDragOverHandler()
        {
            // >> radtreeview-features-dragdrop-customizing-drag-drop-block_13-cs
            DragDropManager.AddDragOverHandler(xTreeView, OnTreeViewDragOver, true);
            // << radtreeview-features-dragdrop-customizing-drag-drop-block_13-cs
        }

        // >> radtreeview-features-dragdrop-customizing-drag-drop-block_15-cs
        private void OnDragOver(object sender, Telerik.Windows.DragDrop.DragEventArgs e)
        {
            var options = DragDropPayloadManager.GetDataFromObject(e.Data, TreeViewDragDropOptions.Key) as TreeViewDragDropOptions;
        }
        // << radtreeview-features-dragdrop-customizing-drag-drop-block_15-cs

        // >> radtreeview-features-dragdrop-customizing-drag-drop-block_17-cs
        private void OnDragOver2(object sender, Telerik.Windows.DragDrop.DragEventArgs e)
        {
            var options = DragDropPayloadManager.GetDataFromObject(e.Data, TreeViewDragDropOptions.Key) as TreeViewDragDropOptions;
            if (options != null && options.DropPosition != Telerik.Windows.Controls.DropPosition.Inside)
            {
                options.DropPosition = Telerik.Windows.Controls.DropPosition.Inside;
                options.UpdateDragVisual();
            }
        }
        // << radtreeview-features-dragdrop-customizing-drag-drop-block_17-cs

    }
}