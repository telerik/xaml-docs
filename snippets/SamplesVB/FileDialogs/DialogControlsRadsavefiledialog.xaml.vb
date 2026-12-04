Imports Telerik.Windows.Controls
Imports System.IO
Imports System.Windows

Namespace WpfApplication.SamplesCS.FileDialogs
    Public Partial Class DialogControlsRadsavefiledialog
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Class Example1Scope
            Private Shared Sub InitializeComponent()
            End Sub
            ' >> radfiledialogs-dialog-controls-radsavefiledialog-example_1_show_a_save_file_dialog-vb
            Public Partial Class MainWindow
                Inherits Window
                Public Sub New()
                    Call InitializeComponent()
                    ShowSaveFileDialog()
                End Sub

                Private Sub ShowSaveFileDialog()
                    Dim saveFileDialog As RadSaveFileDialog = New RadSaveFileDialog()
                    saveFileDialog.Owner = Me
                    saveFileDialog.ShowDialog()
                    If saveFileDialog.DialogResult = True Then
                        Dim selectedFileName = saveFileDialog.FileName
                    End If
                End Sub
            End Class
            ' << radfiledialogs-dialog-controls-radsavefiledialog-example_1_show_a_save_file_dialog-vb
        End Class

        Private Class Example2Scope
            Private Shared Sub InitializeComponent()
            End Sub
            ' >> radfiledialogs-dialog-controls-radsavefiledialog-example_2_open_a_file_stream-vb
            Public Partial Class MainWindow
                Inherits Window
                Public Sub New()
                    Call InitializeComponent()
                    ShowSaveFileDialog()
                End Sub

                Private Sub ShowSaveFileDialog()
                    Dim saveFileDialog As RadSaveFileDialog = New RadSaveFileDialog()
                    saveFileDialog.Owner = Me
                    saveFileDialog.ShowDialog()
                    If saveFileDialog.DialogResult = True Then
                        Dim fileStream As Stream = saveFileDialog.OpenFile()
                    End If
                End Sub
            End Class
            ' << radfiledialogs-dialog-controls-radsavefiledialog-example_2_open_a_file_stream-vb
        End Class

        Private Class Example3Scope
            Private Shared Sub InitializeComponent()
            End Sub
            ' >> radfiledialogs-dialog-controls-radsavefiledialog-example_3_set_the_file_name-vb
            Public Partial Class MainWindow
                Inherits Window
                Public Sub New()
                    Call InitializeComponent()
                    ShowSaveFileDialog()
                End Sub

                Private Sub ShowSaveFileDialog()
                    Dim saveFileDialog As RadSaveFileDialog = New RadSaveFileDialog()
                    saveFileDialog.Owner = Me
                    saveFileDialog.InitialDirectory = "C:\Program Files\Internet Explorer\"
                    saveFileDialog.FileName = "C:\Program Files\Internet Explorer\filetosave.txt"
                    saveFileDialog.ShowDialog()
                End Sub
            End Class
            ' << radfiledialogs-dialog-controls-radsavefiledialog-example_3_set_the_file_name-vb
        End Class
    End Class
End Namespace
