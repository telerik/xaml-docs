Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.FileDialogs
    Public Partial Class FeaturesCommon
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private theOwnerWindow As Window

        Private Sub SettingInitialDirectoryMethod()
            ' >> radfiledialogs-features-common-setting_initial_directory-vb
            Dim saveFileDialog As RadSaveFileDialog = New RadSaveFileDialog()
            saveFileDialog.Owner = Me

            saveFileDialog.InitialDirectory = "C:\Temp\"

            saveFileDialog.ShowDialog()
            ' << radfiledialogs-features-common-setting_initial_directory-vb
        End Sub

        Private Sub SettingInitialLayoutMethod()
            ' >> radfiledialogs-features-common-setting_initial_layout-vb
            Dim saveFileDialog As RadSaveFileDialog = New RadSaveFileDialog()
            saveFileDialog.Owner = Me

            saveFileDialog.InitialSelectedLayout = Telerik.Windows.Controls.FileDialogs.LayoutType.Tiles

            saveFileDialog.ShowDialog()
            ' << radfiledialogs-features-common-setting_initial_layout-vb
        End Sub

        Private Sub DisablingAutomaticExpandingMethod()
            ' >> radfiledialogs-features-common-disabling_the_automatic_expanding_to_current_directory-vb
            Dim openFileDialog As RadOpenFileDialog = New RadOpenFileDialog()
            openFileDialog.Owner = theOwnerWindow
            openFileDialog.ExpandToCurrentDirectory = False
            openFileDialog.ShowDialog()
            ' << radfiledialogs-features-common-disabling_the_automatic_expanding_to_current_directory-vb
        End Sub

        Private Sub EnableShowingHiddenFilesMethod()
            ' >> radfiledialogs-features-common-enable_showing_hidden_files_and_folders-vb
            Dim openFileDialog As RadOpenFileDialog = New RadOpenFileDialog()
            openFileDialog.Owner = Me
            openFileDialog.ShowHiddenFiles = True
            openFileDialog.ShowDialog()
            ' << radfiledialogs-features-common-enable_showing_hidden_files_and_folders-vb
        End Sub

        Private Sub LoadDrivesInBackgroundMethod()
            ' >> radfiledialogs-features-common-load_drives_in_background_thread-vb
            Dim openFileDialog As RadOpenFileDialog = New RadOpenFileDialog()
            openFileDialog.Owner = Me
            openFileDialog.LoadDrivesInBackground = True
            openFileDialog.ShowDialog()
            ' << radfiledialogs-features-common-load_drives_in_background_thread-vb
        End Sub

        Private Sub SetCanUserRenameMethod()
            ' >> radfiledialogs-features-common-set_canuserrename_to_false-vb
            Dim openFileDialog As RadOpenFileDialog = New RadOpenFileDialog()
            openFileDialog.Owner = Me
            openFileDialog.CanUserRename = False
            openFileDialog.ShowDialog()
            ' << radfiledialogs-features-common-set_canuserrename_to_false-vb
        End Sub
    End Class
End Namespace
