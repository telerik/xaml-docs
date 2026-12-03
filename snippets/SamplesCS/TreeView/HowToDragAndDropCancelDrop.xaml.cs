using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.DragDrop;
using Telerik.Windows.Controls.TreeView;

namespace WpfApplication.SamplesCS.TreeView
{
    public partial class HowToDragAndDropCancelDrop : Window
    {
        public HowToDragAndDropCancelDrop()
        {
            this.InitializeComponent();
        }

        private void WireUpDropHandler1()
        {
            // >> radtreeview-how-to-drag-and-drop-cancel-drop-block_1-cs
            DragDropManager.AddDropHandler(this.radTreeView, OnDrop, true);
            // << radtreeview-how-to-drag-and-drop-cancel-drop-block_1-cs
        }

        // >> radtreeview-how-to-drag-and-drop-cancel-drop-block_2-cs
        private void OnDrop(object sender, Telerik.Windows.DragDrop.DragEventArgs e)
        {
            TreeViewDragDropOptions options = DragDropPayloadManager.GetDataFromObject(e.Data, TreeViewDragDropOptions.Key) as TreeViewDragDropOptions;
            if (options != null && options.DragSourceItem != null)
            {
                // cancel the drop operation under a certain condition
                options.DropAction = DropAction.None;
            }
        }
        // << radtreeview-how-to-drag-and-drop-cancel-drop-block_2-cs

        private void WireUpDropHandler2()
        {
            // >> radtreeview-how-to-drag-and-drop-cancel-drop-block_4-cs
            DragDropManager.AddDropHandler(this.radTreeView, OnDrop2, true);
            // << radtreeview-how-to-drag-and-drop-cancel-drop-block_4-cs
        }

        // >> radtreeview-how-to-drag-and-drop-cancel-drop-block_5-cs
        private void OnDrop2(object sender, Telerik.Windows.DragDrop.DragEventArgs e)
        {
            TreeViewDragDropOptions options = DragDropPayloadManager.GetDataFromObject(e.Data, TreeViewDragDropOptions.Key) as TreeViewDragDropOptions;
            if (options != null && options.DragSourceItem != null)
            {
                RadTreeViewItem dropTargetItem = options.DropTargetItem;
                if (dropTargetItem.Header.ToString() == "Football")
                {
                    options.DropAction = DropAction.None;
                }
            }
        }
        // << radtreeview-how-to-drag-and-drop-cancel-drop-block_5-cs

    }
}