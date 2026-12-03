Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.FileDialogs
    Public Partial Class DialogControlsRadopenfolderdialog
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Class Example1Scope
            Private Shared Sub InitializeComponent()
            End Sub
            ' >> radfiledialogs-dialog-controls-radopenfolderdialog-example_1_show_a_open_folder_dialog-vb
            Public Partial Class MainWindow
                Inherits Window
                Public Sub New()
                    Call InitializeComponent()
                    AddHandler Loaded, AddressOf MainWindow_Loaded
                End Sub

                Private Sub MainWindow_Loaded(sender As Object, e As RoutedEventArgs)
                    ShowOpenFolderDialog()
                End Sub

                Private Sub ShowOpenFolderDialog()
                    Dim openFolderDialog As RadOpenFolderDialog = New RadOpenFolderDialog()
                    openFolderDialog.Owner = Me
                    openFolderDialog.ShowDialog()
                    If openFolderDialog.DialogResult = True Then
                        Dim folderName = openFolderDialog.FileName
                    End If
                End Sub
            End Class
            ' << radfiledialogs-dialog-controls-radopenfolderdialog-example_1_show_a_open_folder_dialog-vb
        End Class

        Private Class Example3Scope
            Private Shared Sub InitializeComponent()
            End Sub
            ' >> radfiledialogs-dialog-controls-radopenfolderdialog-example_3_enable_multiple_selection-vb
            Public Partial Class MainWindow
                Inherits Window
                Public Sub New()
                    Call InitializeComponent()
                    AddHandler Loaded, AddressOf MainWindow_Loaded
                End Sub

                Private Sub MainWindow_Loaded(sender As Object, e As RoutedEventArgs)
                    ShowOpenFolderDialog()
                End Sub

                Private Sub ShowOpenFolderDialog()
                    Dim openFolderDialog As RadOpenFolderDialog = New RadOpenFolderDialog()
                    openFolderDialog.Owner = Me
                    openFolderDialog.Multiselect = True
                    openFolderDialog.ShowDialog()
                End Sub
            End Class
            ' << radfiledialogs-dialog-controls-radopenfolderdialog-example_3_enable_multiple_selection-vb
        End Class

        Private Class Example3bScope
            Private Shared Sub InitializeComponent()
            End Sub
            ' >> radfiledialogs-dialog-controls-radopenfolderdialog-example_3_get_the_selected_folder_names-vb
            Public Partial Class MainWindow
                Inherits Window
                Public Sub New()
                    Call InitializeComponent()
                    AddHandler Loaded, AddressOf MainWindow_Loaded
                End Sub

                Private Sub MainWindow_Loaded(sender As Object, e As RoutedEventArgs)
                    ShowOpenFolderDialog()
                End Sub

                Private Sub ShowOpenFolderDialog()
                    Dim openFolderDialog As RadOpenFolderDialog = New RadOpenFolderDialog()
                    openFolderDialog.Owner = Me
                    openFolderDialog.ShowDialog()
                    If openFolderDialog.DialogResult = True Then
                        Dim folderPath = openFolderDialog.FileName
                        Dim folderPaths = openFolderDialog.FileNames
                        Dim folderNames = openFolderDialog.SafeFileNames
                    End If
                End Sub
            End Class
            ' << radfiledialogs-dialog-controls-radopenfolderdialog-example_3_get_the_selected_folder_names-vb
        End Class

        Private Sub Example4Method()
            ' >> radfiledialogs-dialog-controls-radopenfolderdialog-example_4_set_restoredirectory_property-vb
            Dim openFolderDialog As RadOpenFolderDialog = New RadOpenFolderDialog()
            openFolderDialog.RestoreDirectory = True
            ' << radfiledialogs-dialog-controls-radopenfolderdialog-example_4_set_restoredirectory_property-vb
        End Sub
    End Class
End Namespace
