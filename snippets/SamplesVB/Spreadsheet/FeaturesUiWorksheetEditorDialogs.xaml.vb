Imports Telerik.Windows.Controls
Imports System.Windows
Imports Telerik.Windows.Controls.Spreadsheet.Dialogs
Imports System.Windows.Input

Namespace WpfApplication.SamplesCS.Spreadsheet
    Public Partial Class FeaturesUiWorksheetEditorDialogs
        Inherits Window
        Private radSpreadsheet As RadSpreadsheet

        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub Block1Method()
            ' >> radspreadsheet-features-ui-worksheet-editor-dialogs-block_1-vb
            Dim findAndReplaceDialog = radSpreadsheet.ActiveWorksheetEditor.Dialogs.FindAndReplaceDialog
            ' << radspreadsheet-features-ui-worksheet-editor-dialogs-block_1-vb
        End Sub

        ' >> radspreadsheet-features-ui-worksheet-editor-dialogs-block_2-vb
        Public Class CustomFindAndReplaceDialogContent
            Inherits FindAndReplaceDialogContent
            Public Sub New()
            End Sub

            Protected Overrides Sub OnKeyDown(e As KeyEventArgs)
                If e.Key = Key.Escape Then
                    Close()
                ElseIf e.Key = Key.Enter Then
                    FindNextCommand.Execute(Nothing)
                End If
            End Sub
        End Class
        ' << radspreadsheet-features-ui-worksheet-editor-dialogs-block_2-vb

        Private Sub Block3Method()
            ' >> radspreadsheet-features-ui-worksheet-editor-dialogs-block_3-vb
            radSpreadsheet.ActiveWorksheetEditor.Dialogs.FindAndReplaceDialog = New CustomFindAndReplaceDialogContent()
            ' << radspreadsheet-features-ui-worksheet-editor-dialogs-block_3-vb
        End Sub
    End Class
End Namespace
