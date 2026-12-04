using Telerik.Windows.Controls;
using Telerik.Windows.Controls.FileDialogs.DragDrop;
using DragDropState = Telerik.Windows.Controls.FileDialogs.DragDrop.DragDropState;
using System.IO;
using System.Linq;
using System.Windows;

namespace WpfApplication.SamplesCS.FileDialogs
{
    public partial class FeaturesDragDropCustomizeDragDropBehavior : Window
    {
        public FeaturesDragDropCustomizeDragDropBehavior()
        {
            this.InitializeComponent();
        }

        // >> radfiledialogs-features-drag-drop-customize-drag-drop-behavior-example_1_custom_drag_drop_behavior-cs
        public class CustomFileBrowserDragDropBehavior : FileBrowserDragDropBehavior
        {
            public override bool CanStartDrag(DragDropState state)
            {
                // Here we implement the custom logic that checks if the dragged item is a file or a folder.
                string draggedFilePath = state.DraggedFiles.FirstOrDefault();
                FileAttributes fileAttributes = File.GetAttributes(draggedFilePath);
                if ((fileAttributes & FileAttributes.Directory) == FileAttributes.Directory)
                {
                    return false;
                }
                else
                {
                    return base.CanStartDrag(state);
                }
            }
        }
        // << radfiledialogs-features-drag-drop-customize-drag-drop-behavior-example_1_custom_drag_drop_behavior-cs

        private Window theOwnerWindow;

        // >> radfiledialogs-features-drag-drop-customize-drag-drop-behavior-example_2_setting_the_custom_behavior-cs
        private void Example2Method()
        {
            RadOpenFileDialog openFileDialog = new RadOpenFileDialog();
            openFileDialog.Owner = theOwnerWindow;
            openFileDialog.DragDropBehavior = new CustomFileBrowserDragDropBehavior();
            openFileDialog.ShowDialog();
        }
        // << radfiledialogs-features-drag-drop-customize-drag-drop-behavior-example_2_setting_the_custom_behavior-cs
    }
}