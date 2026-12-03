Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.FileDialogs
    Public Partial Class FeaturesDragDropOverview
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private theOwnerWindow As Window

        Private Sub Example1Method()
            ' >> radfiledialogs-features-drag-drop-overview-example_1_disabling_drag_and_drop-vb
            Dim saveFileDialog As RadSaveFileDialog = New RadSaveFileDialog()
            saveFileDialog.Owner = theOwnerWindow
            saveFileDialog.IsDragDropEnabled = False
            saveFileDialog.ShowDialog()
            ' << radfiledialogs-features-drag-drop-overview-example_1_disabling_drag_and_drop-vb
        End Sub
    End Class
End Namespace
