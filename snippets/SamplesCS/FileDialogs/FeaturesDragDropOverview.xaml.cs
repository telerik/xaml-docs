using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.FileDialogs
{
    public partial class FeaturesDragDropOverview : Window
    {
        public FeaturesDragDropOverview()
        {
            this.InitializeComponent();
        }

        private Window theOwnerWindow;

        private void Example1Method()
        {
            // >> radfiledialogs-features-drag-drop-overview-example_1_disabling_drag_and_drop-cs
            RadSaveFileDialog saveFileDialog = new RadSaveFileDialog();
            saveFileDialog.Owner = theOwnerWindow;
            saveFileDialog.IsDragDropEnabled = false;
            saveFileDialog.ShowDialog();
            // << radfiledialogs-features-drag-drop-overview-example_1_disabling_drag_and_drop-cs
        }
    }
}