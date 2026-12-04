Imports System.Windows
Imports Telerik.Windows.Documents.Model

Namespace WpfApplication.SamplesCS.RichTextBox
    Public Partial Class FeaturesRaddocumenteditor
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub InsertTableRows(document As RadDocument)
            ' >> radrichtextbox-features-raddocumenteditor-block_2-vb
            Dim documentEditor As RadDocumentEditor = New RadDocumentEditor(document)
            ' << radrichtextbox-features-raddocumenteditor-block_2-vb

            ' >> radrichtextbox-features-raddocumenteditor-block_4-vb
            documentEditor.BeginUndoGroup()

            If documentEditor.Document.CaretPosition.IsPositionInsideTable Then
                documentEditor.InsertTableRow()
                documentEditor.InsertTableRow()
                documentEditor.InsertTableRow()
                documentEditor.Document.Selection.Clear()
            End If

            documentEditor.EndUndoGroup("Insert three table rows")
            ' << radrichtextbox-features-raddocumenteditor-block_4-vb

            ' >> radrichtextbox-features-raddocumenteditor-block_6-vb
            documentEditor.BeginUndoGroup()

            If documentEditor.Document.CaretPosition.IsPositionInsideTable Then
                documentEditor.InsertTableRow()
                documentEditor.InsertTableRow()
                documentEditor.InsertTableRow()
                documentEditor.Document.Selection.Clear()
            End If

            documentEditor.CancelUndoGroup()
            ' << radrichtextbox-features-raddocumenteditor-block_6-vb
        End Sub

    End Class
End Namespace
