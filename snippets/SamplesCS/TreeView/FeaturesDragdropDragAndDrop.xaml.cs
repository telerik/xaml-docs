using Telerik.Windows.Controls;
using System.Windows;
using System.Windows.Controls;

namespace WpfApplication.SamplesCS.TreeView
{
    public partial class FeaturesDragdropDragAndDrop : Window
    {
        public FeaturesDragdropDragAndDrop()
        {
            this.InitializeComponent();
        }

        // >> radtreeview-features-dragdrop-drag-and-drop-block_2-cs
        private void EnableDragAndDrop()
        {
            radTreeView.IsDragDropEnabled = true;
        }
        // << radtreeview-features-dragdrop-drag-and-drop-block_2-cs

        // >> radtreeview-features-dragdrop-drag-and-drop-block_5-cs
        private void EnableDragOfMultipleNodes()
        {
            radTreeView.SelectionMode = SelectionMode.Multiple;
        }
        // << radtreeview-features-dragdrop-drag-and-drop-block_5-cs

    }
}