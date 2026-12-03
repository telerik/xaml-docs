using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.FileDialogs
{
    public partial class FeaturesCommon : Window
    {
        public FeaturesCommon()
        {
            this.InitializeComponent();
        }

        private Window theOwnerWindow;

        private void SettingInitialDirectoryMethod()
        {
            // >> radfiledialogs-features-common-setting_initial_directory-cs
            RadSaveFileDialog saveFileDialog = new RadSaveFileDialog();
            saveFileDialog.Owner = this;

            saveFileDialog.InitialDirectory = @"C:\Temp\";

            saveFileDialog.ShowDialog();
            // << radfiledialogs-features-common-setting_initial_directory-cs
        }

        private void SettingInitialLayoutMethod()
        {
            // >> radfiledialogs-features-common-setting_initial_layout-cs
            RadSaveFileDialog saveFileDialog = new RadSaveFileDialog();
            saveFileDialog.Owner = this;

            saveFileDialog.InitialSelectedLayout = Telerik.Windows.Controls.FileDialogs.LayoutType.Tiles;

            saveFileDialog.ShowDialog();
            // << radfiledialogs-features-common-setting_initial_layout-cs
        }

        private void DisablingAutomaticExpandingMethod()
        {
            // >> radfiledialogs-features-common-disabling_the_automatic_expanding_to_current_directory-cs
            RadOpenFileDialog openFileDialog = new RadOpenFileDialog();
            openFileDialog.Owner = theOwnerWindow;
            openFileDialog.ExpandToCurrentDirectory = false;
            openFileDialog.ShowDialog();
            // << radfiledialogs-features-common-disabling_the_automatic_expanding_to_current_directory-cs
        }

        private void EnableShowingHiddenFilesMethod()
        {
            // >> radfiledialogs-features-common-enable_showing_hidden_files_and_folders-cs
            RadOpenFileDialog openFileDialog = new RadOpenFileDialog();
            openFileDialog.Owner = this;
            openFileDialog.ShowHiddenFiles = true;
            openFileDialog.ShowDialog();
            // << radfiledialogs-features-common-enable_showing_hidden_files_and_folders-cs
        }

        private void LoadDrivesInBackgroundMethod()
        {
            // >> radfiledialogs-features-common-load_drives_in_background_thread-cs
            RadOpenFileDialog openFileDialog = new RadOpenFileDialog();
            openFileDialog.Owner = this;
            openFileDialog.LoadDrivesInBackground = true;
            openFileDialog.ShowDialog();
            // << radfiledialogs-features-common-load_drives_in_background_thread-cs
        }

        private void SetCanUserRenameMethod()
        {
            // >> radfiledialogs-features-common-set_canuserrename_to_false-cs
            RadOpenFileDialog openFileDialog = new RadOpenFileDialog();
            openFileDialog.Owner = this;
            openFileDialog.CanUserRename = false;
            openFileDialog.ShowDialog();
            // << radfiledialogs-features-common-set_canuserrename_to_false-cs
        }
    }
}