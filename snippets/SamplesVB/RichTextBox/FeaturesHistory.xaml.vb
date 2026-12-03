Imports Telerik.Windows.Controls
Imports System.Windows
Imports Telerik.Windows.Documents.Model

Namespace WpfApplication.SamplesCS.RichTextBox
    Public Partial Class FeaturesHistory
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private ReadOnly radRichTextBox As RadRichTextBox = New RadRichTextBox()

        Private Sub ConfigureHistory()
            ' >> radrichtextbox-features-history-block_2-vb
            radRichTextBox.Document.History.IsEnabled = False
            ' << radrichtextbox-features-history-block_2-vb

            ' >> radrichtextbox-features-history-block_4-vb
            radRichTextBox.Document.History.Clear()
            ' << radrichtextbox-features-history-block_4-vb
        End Sub

        ' >> radrichtextbox-features-history-block_6-vb
        Private Sub UndoAction()
            radRichTextBox.Undo()
        End Sub
        Private Sub RedoAction()
            radRichTextBox.Redo()
        End Sub
        ' << radrichtextbox-features-history-block_6-vb

        Private Sub SetHistoryDepth()
            ' >> radrichtextbox-features-history-block_8-vb
            radRichTextBox.Document.History.Depth = 500
            ' << radrichtextbox-features-history-block_8-vb
        End Sub

        Private Sub InsertRowsInUndoGroup(documentEditor As RadDocumentEditor)
            ' >> radrichtextbox-features-history-block_10-vb
            documentEditor.BeginUndoGroup()

            If documentEditor.Document.CaretPosition.IsPositionInsideTable Then
                documentEditor.InsertTableRow()
                documentEditor.InsertTableRow()
                documentEditor.InsertTableRow()
                documentEditor.Document.Selection.Clear()
            End If

            documentEditor.EndUndoGroup("Insert three table rows")
            ' << radrichtextbox-features-history-block_10-vb
        End Sub

        Private Sub CancelRowInsertionUndoGroup(documentEditor As RadDocumentEditor)
            ' >> radrichtextbox-features-history-block_12-vb
            documentEditor.BeginUndoGroup()

            If documentEditor.Document.CaretPosition.IsPositionInsideTable Then
                documentEditor.InsertTableRow()
                documentEditor.InsertTableRow()
                documentEditor.InsertTableRow()
                documentEditor.Document.Selection.Clear()
            End If

            documentEditor.CancelUndoGroup()
            ' << radrichtextbox-features-history-block_12-vb
        End Sub
    End Class
End Namespace
