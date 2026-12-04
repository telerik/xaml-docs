Imports Telerik.Windows.Controls
Imports System.IO
Imports System.Windows

Namespace WpfApplication.SamplesCS.FileDialogs
    Public Partial Class DialogControlsRadopenfiledialog
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Class Example1Scope
            Private Shared Sub InitializeComponent()
            End Sub
            ' >> radfiledialogs-dialog-controls-radopenfiledialog-example_1_show_a_open_file_dialog-vb
            Public Partial Class MainWindow
                Inherits Window
                Public Sub New()
                    Call InitializeComponent()
                    ShowOpenFileDialog()
                End Sub

                Private Sub ShowOpenFileDialog()
                    Dim openFileDialog As RadOpenFileDialog = New RadOpenFileDialog()
                    openFileDialog.Owner = Me
                    openFileDialog.ShowDialog()
                    If openFileDialog.DialogResult = True Then
                        Dim fileName = openFileDialog.FileName
                    End If
                End Sub
            End Class
            ' << radfiledialogs-dialog-controls-radopenfiledialog-example_1_show_a_open_file_dialog-vb
        End Class

        Private Class Example2Scope
            Private Shared Sub InitializeComponent()
            End Sub
            ' >> radfiledialogs-dialog-controls-radopenfiledialog-example_2_open_a_file_stream-vb
            Public Partial Class MainWindow
                Inherits Window
                Public Sub New()
                    Call InitializeComponent()
                    ShowOpenFileDialog()
                End Sub

                Private Sub ShowOpenFileDialog()
                    Dim openFileDialog As RadOpenFileDialog = New RadOpenFileDialog()
                    openFileDialog.Owner = Me
                    openFileDialog.ShowDialog()
                    If openFileDialog.DialogResult = True Then
                        Dim fileStream As Stream = openFileDialog.OpenFile()
                    End If
                End Sub
            End Class
            ' << radfiledialogs-dialog-controls-radopenfiledialog-example_2_open_a_file_stream-vb
        End Class

        ' >> radfiledialogs-dialog-controls-radopenfiledialog-example_3_enable_multiple_selection-vb
        Private Sub ShowOpenFileDialog()
            Dim openFileDialog As RadOpenFileDialog = New RadOpenFileDialog()
            openFileDialog.Owner = Me
            openFileDialog.Multiselect = True
            openFileDialog.ShowDialog()
        End Sub
        ' << radfiledialogs-dialog-controls-radopenfiledialog-example_3_enable_multiple_selection-vb

        Private Class Example3Scope
            Private Shared Sub InitializeComponent()
            End Sub
            ' >> radfiledialogs-dialog-controls-radopenfiledialog-example_3_get_the_selected_file_names-vb
            Public Partial Class MainWindow
                Inherits Window
                Public Sub New()
                    Call InitializeComponent()
                    ShowOpenFileDialog()
                End Sub

                Private Sub ShowOpenFileDialog()
                    Dim openFileDialog As RadOpenFileDialog = New RadOpenFileDialog()
                    openFileDialog.Owner = Me
                    openFileDialog.Multiselect = True
                    openFileDialog.ShowDialog()
                    If openFileDialog.DialogResult = True Then
                        Dim filePath = openFileDialog.FileName
                        Dim filePaths = openFileDialog.FileNames
                        Dim fileNames = openFileDialog.SafeFileNames
                    End If
                End Sub
            End Class
            ' << radfiledialogs-dialog-controls-radopenfiledialog-example_3_get_the_selected_file_names-vb
        End Class

        Private Sub Example4Method()
            ' >> radfiledialogs-dialog-controls-radopenfiledialog-example_4_set_restoredirectory_property-vb
            Dim openFileDialog As RadOpenFileDialog = New RadOpenFileDialog()
            openFileDialog.RestoreDirectory = True
            ' << radfiledialogs-dialog-controls-radopenfiledialog-example_4_set_restoredirectory_property-vb
        End Sub

        Private Class Example4bScope
            Private Shared Sub InitializeComponent()
            End Sub
            ' >> radfiledialogs-dialog-controls-radopenfiledialog-example_4_enabling_the_readonly_checkbox-vb
            Public Partial Class MainWindow
                Inherits Window
                Public Sub New()
                    Call InitializeComponent()
                    ShowOpenFileDialog()
                End Sub

                Private Sub ShowOpenFileDialog()
                    Dim openFileDialog As RadOpenFileDialog = New RadOpenFileDialog()
                    openFileDialog.Owner = Me
                    openFileDialog.ShowReadOnly = True
                    openFileDialog.ReadOnlyChecked = True
                    openFileDialog.ShowDialog()
                End Sub
            End Class
            ' << radfiledialogs-dialog-controls-radopenfiledialog-example_4_enabling_the_readonly_checkbox-vb
        End Class

        Private Class Example5Scope
            Private Shared Sub InitializeComponent()
            End Sub
            ' >> radfiledialogs-dialog-controls-radopenfiledialog-example_5_using_the_dereferencelinks_property-vb
            Public Partial Class MainWindow
                Inherits Window
                Public Sub New()
                    Call InitializeComponent()
                    ShowOpenFileDialog()
                End Sub

                Private Sub ShowOpenFileDialog()
                    Dim openFileDialog As RadOpenFileDialog = New RadOpenFileDialog()
                    openFileDialog.Owner = Me
                    openFileDialog.DereferenceLinks = True
                    openFileDialog.ShowDialog()
                    If openFileDialog.DialogResult = True Then
                        Dim filePath = openFileDialog.FileName
                        ' If the selected file was C:\Users\\<user>\Desktop\Shortcut.lnk, for example,
                        ' the FileName property will now contain the actual location of the file,
                        ' for example - C:\Program Files\Program\Shortcut.exe.
                    End If
                End Sub
            End Class
            ' << radfiledialogs-dialog-controls-radopenfiledialog-example_5_using_the_dereferencelinks_property-vb
        End Class
    End Class
End Namespace
