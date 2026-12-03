using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.DragDrop;
using Telerik.Windows.Controls.TreeView;

namespace WpfApplication.SamplesCS.TreeView
{
    public partial class HowToDragAndDropSetDragCueFeedbackDenyDrop : Window
    {
        internal class Division
        {
        }

        public HowToDragAndDropSetDragCueFeedbackDenyDrop()
        {
            this.InitializeComponent();
        }

        private void OnDragOver(object sender, Telerik.Windows.DragDrop.DragEventArgs e)
        {
        }

        private void WireUpDragOverHandler()
        {
            // >> radtreeview-how-to-drag-and-drop-set-drag-cue-feedback-deny-drop-block_2-cs
            DragDropManager.AddDragOverHandler(xTreeView, OnDragOver, true);
            // << radtreeview-how-to-drag-and-drop-set-drag-cue-feedback-deny-drop-block_2-cs
        }

        // >> radtreeview-how-to-drag-and-drop-set-drag-cue-feedback-deny-drop-block_4-cs
        private void OnDragOverTree(object sender, Telerik.Windows.DragDrop.DragEventArgs e)
        {
            var options = DragDropPayloadManager.GetDataFromObject(e.Data, TreeViewDragDropOptions.Key) as TreeViewDragDropOptions;
            if (options != null && options.DropPosition == Telerik.Windows.Controls.DropPosition.Inside && options.DropTargetItem != null && options.DropTargetItem.Item is Division)
            {
                options.DropAction = DropAction.None;
            }
        }
        // << radtreeview-how-to-drag-and-drop-set-drag-cue-feedback-deny-drop-block_4-cs

    }
}

namespace WpfApplication.SamplesCS.TreeView.HowToDragAndDropSetDragCueFeedbackDenyDropStage2
{
    using WpfApplication.SamplesCS.TreeView;
    using Division = WpfApplication.SamplesCS.TreeView.HowToDragAndDropSetDragCueFeedbackDenyDrop.Division;

    public class DragOverTreeHandler
    {
        // >> radtreeview-how-to-drag-and-drop-set-drag-cue-feedback-deny-drop-block_6-cs
        private void OnDragOverTree(object sender, Telerik.Windows.DragDrop.DragEventArgs e)
        {
            var options = DragDropPayloadManager.GetDataFromObject(e.Data, TreeViewDragDropOptions.Key) as TreeViewDragDropOptions;
            if (options != null && options.DropPosition == Telerik.Windows.Controls.DropPosition.Inside && options.DropTargetItem != null && options.DropTargetItem.Item is Division)
            {
                options.DropAction = DropAction.None;
                var dragVisual = options.DragVisual as TreeViewDragVisual;
                if (dragVisual != null)
                {
                    dragVisual.IsDropPossible = false;
                    dragVisual.DropActionText = "Cannot drop into ";
                }

            }
        }
        // << radtreeview-how-to-drag-and-drop-set-drag-cue-feedback-deny-drop-block_6-cs
    }
}