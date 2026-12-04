using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.DragDrop;
using Telerik.Windows.Controls.TreeView;

namespace WpfApplication.SamplesCS.TreeView
{
    public partial class HowToDragAndDropCancelDragStart : Window
    {
        public HowToDragAndDropCancelDragStart()
        {
            this.InitializeComponent();
        }

        private void WireUpDragInitializeHandler1()
        {
            // >> radtreeview-how-to-drag-and-drop-cancel-drag-start-block_1-cs
            DragDropManager.AddDragInitializeHandler(this.radTreeView, OnTreeViewDragInitialize, true);
            // << radtreeview-how-to-drag-and-drop-cancel-drag-start-block_1-cs
        }

        // >> radtreeview-how-to-drag-and-drop-cancel-drag-start-block_2-cs
        private void OnTreeViewDragInitialize(object sender, DragInitializeEventArgs e)
        {
            // If the drag should be canceled set the data and the visual to null
            e.Data = null;
            e.DragVisual = null;
        }
        // << radtreeview-how-to-drag-and-drop-cancel-drag-start-block_2-cs

        private void WireUpDragInitializeHandler2()
        {
            // >> radtreeview-how-to-drag-and-drop-cancel-drag-start-block_4-cs
            DragDropManager.AddDragInitializeHandler(this.radTreeView, OnTreeViewDragInitialize2, true);
            // << radtreeview-how-to-drag-and-drop-cancel-drag-start-block_4-cs
        }

        // >> radtreeview-how-to-drag-and-drop-cancel-drag-start-block_5-cs
        private void OnTreeViewDragInitialize2(object sender, DragInitializeEventArgs e)
        {
            TreeViewDragDropOptions options = DragDropPayloadManager.GetDataFromObject(e.Data, TreeViewDragDropOptions.Key) as TreeViewDragDropOptions;
            if (options != null && options.DragSourceItem != null)
            {
                RadTreeViewItem draggedItem = options.DragSourceItem;
                if (draggedItem.Header.Equals("Sport Categories"))
                {
                    e.Data = null;
                    e.DragVisual = null;
                }
            }
        }
        // << radtreeview-how-to-drag-and-drop-cancel-drag-start-block_5-cs

    }
}