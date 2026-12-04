using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.DragDrop;
using Telerik.Windows.Controls.TreeView;

namespace WpfApplication.SamplesCS.TreeView
{
    public partial class HowToDragAndDropEnabledDropInsideOnly : Window
    {
        private RadTreeView xTreeView;

        public HowToDragAndDropEnabledDropInsideOnly()
        {
            this.InitializeComponent();
        }

        private void WireUpDragOverHandler()
        {
            // >> radtreeview-how-to-drag-and-drop-enabled-drop-inside-only-block_2-cs
            DragDropManager.AddDragOverHandler(xTreeView, OnDragOver, true);
            // << radtreeview-how-to-drag-and-drop-enabled-drop-inside-only-block_2-cs
        }

        // >> radtreeview-how-to-drag-and-drop-enabled-drop-inside-only-block_4-cs
        private void OnDragOver(object sender, Telerik.Windows.DragDrop.DragEventArgs e)
        {
            var options = DragDropPayloadManager.GetDataFromObject(e.Data, TreeViewDragDropOptions.Key) as TreeViewDragDropOptions;
            if (options != null && options.DropPosition != Telerik.Windows.Controls.DropPosition.Inside)
            {
                options.DropPosition = Telerik.Windows.Controls.DropPosition.Inside;
                options.UpdateDragVisual();
            }
        }
        // << radtreeview-how-to-drag-and-drop-enabled-drop-inside-only-block_4-cs

    }
}