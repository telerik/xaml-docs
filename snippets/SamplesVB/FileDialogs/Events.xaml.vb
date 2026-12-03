Imports Telerik.Windows.Controls
Imports Telerik.Windows.Controls.FileDialogs
Imports System.Windows

Namespace WpfApplication.SamplesCS.FileDialogs
    Public Partial Class Events
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radfiledialogs-events-example_1_cancel_dialog_closing-vb
        Private Sub OnFileDialogPreviewClosed(sender As Object, e As WindowPreviewClosedEventArgs)
            e.Cancel = True
        End Sub
        ' << radfiledialogs-events-example_1_cancel_dialog_closing-vb

        ' >> radfiledialogs-events-example_2_showing_an_alert_when_an_error_appears-vb
        Private Sub OnFileDialogExceptionRaised(sender As Object, e As FileBrowserExceptionRaisedEventArgs)
            MessageBox.Show(e.Exception.Message)
        End Sub
        ' << radfiledialogs-events-example_2_showing_an_alert_when_an_error_appears-vb

        ' >> radfiledialogs-events-example_3_filtering_the_d_and_k_directories-vb
        Private Sub OnFileDialogDirectoryRequesting(sender As Object, e As DirectoryRequestingEventArgs)
            If e.Directory.FullName.StartsWith("D:\\") OrElse e.Directory.FullName.StartsWith("K:\\") Then
                e.Cancel = True
            End If
        End Sub
        ' << radfiledialogs-events-example_3_filtering_the_d_and_k_directories-vb

        ' >> radfiledialogs-events-example_4_disable_navigation_to_the_program_files_folder-vb
        Private Sub OnFileDialogDirectoryNavigating(sender As Object, e As DirectoryNavigatingEventArgs)
            If Equals(e.DirectoryPath, "C:\\Program Files") Then
                e.Cancel = True
            End If
        End Sub
        ' << radfiledialogs-events-example_4_disable_navigation_to_the_program_files_folder-vb

        ' >> radfiledialogs-events-example_5_canceling_context_menu_opening_and_adding_only_new_folder_and_paste_options_in_the_short_menu-vb
        Private Sub OnFileDialogShellContextMenuOpening(sender As Object, e As ContextMenuOpeningEventArgs)
            If e.SelectedFiles.Count > 0 AndAlso Equals(e.SelectedFiles(0).Path, "C:\\Program Files") Then
                e.Cancel = True
            Else
                e.ShortContextMenuOptions = ShortContextMenuOptions.Paste Or ShortContextMenuOptions.NewFolder
            End If
        End Sub
        ' << radfiledialogs-events-example_5_canceling_context_menu_opening_and_adding_only_new_folder_and_paste_options_in_the_short_menu-vb

        Private Class Example6Scope
            ' >> radfiledialogs-events-example_6_checking_if_the_click_was_on_an_empty_space-vb
            Private Sub OnFileDialogShellContextMenuOpening(sender As Object, e As ContextMenuOpeningEventArgs)
                If e.IsOpeningOnEmptySpace Then
                    ' do something
                End If
            End Sub
            ' << radfiledialogs-events-example_6_checking_if_the_click_was_on_an_empty_space-vb
        End Class

        ' >> radfiledialogs-events-example_7_cancel_the_renaming_operation_for_certain_a_file_directory-vb
        Private Sub OnFileDialogRenaming(sender As Object, e As RenamingEventArgs)
            If e.FileInfo.Path.StartsWith("C:\Windows") Then
                e.Cancel = True
            End If
        End Sub
        ' << radfiledialogs-events-example_7_cancel_the_renaming_operation_for_certain_a_file_directory-vb
    End Class
End Namespace
