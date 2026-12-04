Imports Telerik.Windows.Controls.FileDialogs
Imports System.Windows

Namespace WpfApplication.SamplesCS.FileDialogs
    Public Partial Class DialogControlsExplorercontrol
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private explorerControl As ExplorerControl

        Private Sub Example1Method()
            ' >> radfiledialogs-dialog-controls-explorercontrol-getting_the_first_item_from_the_selected_files_folders-vb
            Dim selectedFile = explorerControl.SelectedFileNames(0)
            ' << radfiledialogs-dialog-controls-explorercontrol-getting_the_first_item_from_the_selected_files_folders-vb
        End Sub
    End Class
End Namespace
