using Telerik.Windows.Controls;
using Telerik.Windows.Controls.FileDialogs;
using System.Windows;

namespace WpfApplication.SamplesCS.FileDialogs
{
    public partial class Events : Window
    {
        public Events()
        {
            this.InitializeComponent();
        }

        // >> radfiledialogs-events-example_1_cancel_dialog_closing-cs
        private void OnFileDialogPreviewClosed(object sender, WindowPreviewClosedEventArgs e)
        {
            e.Cancel = true;
        }
        // << radfiledialogs-events-example_1_cancel_dialog_closing-cs

        // >> radfiledialogs-events-example_2_showing_an_alert_when_an_error_appears-cs
        private void OnFileDialogExceptionRaised(object sender, FileBrowserExceptionRaisedEventArgs e)
        {
            MessageBox.Show(e.Exception.Message);
        }
        // << radfiledialogs-events-example_2_showing_an_alert_when_an_error_appears-cs

        // >> radfiledialogs-events-example_3_filtering_the_d_and_k_directories-cs
        private void OnFileDialogDirectoryRequesting(object sender, Telerik.Windows.Controls.FileDialogs.DirectoryRequestingEventArgs e)
        {
            if (e.Directory.FullName.StartsWith("D:\\\\") || e.Directory.FullName.StartsWith("K:\\\\"))
            {
                e.Cancel = true;
            }
        }
        // << radfiledialogs-events-example_3_filtering_the_d_and_k_directories-cs

        // >> radfiledialogs-events-example_4_disable_navigation_to_the_program_files_folder-cs
        private void OnFileDialogDirectoryNavigating(object sender, Telerik.Windows.Controls.FileDialogs.DirectoryNavigatingEventArgs e)
        {
            if (e.DirectoryPath == "C:\\\\Program Files")
            {
                e.Cancel = true;
            }
        }
        // << radfiledialogs-events-example_4_disable_navigation_to_the_program_files_folder-cs

        // >> radfiledialogs-events-example_5_canceling_context_menu_opening_and_adding_only_new_folder_and_paste_options_in_the_short_menu-cs
        private void OnFileDialogShellContextMenuOpening(object sender, Telerik.Windows.Controls.FileDialogs.ContextMenuOpeningEventArgs e)
        {
            if (e.SelectedFiles.Count > 0 && e.SelectedFiles[0].Path == "C:\\\\Program Files")
            {
                e.Cancel = true;
            }
            else
            {
                e.ShortContextMenuOptions = ShortContextMenuOptions.Paste | ShortContextMenuOptions.NewFolder;
            }
        }
        // << radfiledialogs-events-example_5_canceling_context_menu_opening_and_adding_only_new_folder_and_paste_options_in_the_short_menu-cs

        private class Example6Scope
        {
            // >> radfiledialogs-events-example_6_checking_if_the_click_was_on_an_empty_space-cs
            private void OnFileDialogShellContextMenuOpening(object sender, Telerik.Windows.Controls.FileDialogs.ContextMenuOpeningEventArgs e)
            {
                if (e.IsOpeningOnEmptySpace)
                {
                    // do something
                }
            }
            // << radfiledialogs-events-example_6_checking_if_the_click_was_on_an_empty_space-cs
        }

        // >> radfiledialogs-events-example_7_cancel_the_renaming_operation_for_certain_a_file_directory-cs
        private void OnFileDialogRenaming(object sender, Telerik.Windows.Controls.FileDialogs.RenamingEventArgs e)
        {
            if (e.FileInfo.Path.StartsWith("C:\\Windows"))
            {
                e.Cancel = true;
            }
        }
        // << radfiledialogs-events-example_7_cancel_the_renaming_operation_for_certain_a_file_directory-cs
    }
}