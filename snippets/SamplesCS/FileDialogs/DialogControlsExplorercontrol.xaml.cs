using Telerik.Windows.Controls;
using Telerik.Windows.Controls.FileDialogs;
using System.Windows;

namespace WpfApplication.SamplesCS.FileDialogs
{
    public partial class DialogControlsExplorercontrol : Window
    {
        public DialogControlsExplorercontrol()
        {
            this.InitializeComponent();
        }

        private ExplorerControl explorerControl;

        private void Example1Method()
        {
            // >> radfiledialogs-dialog-controls-explorercontrol-getting_the_first_item_from_the_selected_files_folders-cs
            string selectedFile = this.explorerControl.SelectedFileNames[0];
            // << radfiledialogs-dialog-controls-explorercontrol-getting_the_first_item_from_the_selected_files_folders-cs
        }
    }
}