Imports Telerik.Windows.Controls
Imports System.Windows
Imports Telerik.Windows.Documents.Model

Namespace WpfApplication.SamplesCS.RichTextBox
    Public Partial Class FeaturesMailMergeInsertNewLineInMergeField
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private ReadOnly radRichTextBox As RadRichTextBox = New RadRichTextBox()

        Private Sub InsertNewLine(radDocumentEditor As RadDocumentEditor)
            ' >> radrichtextbox-features-mail-merge-insert-new-line-in-merge-field-block_2-vb

            radDocumentEditor.Insert(vbVerticalTab)
            ' << radrichtextbox-features-mail-merge-insert-new-line-in-merge-field-block_2-vb
        End Sub

        Private Sub CreateNewLineSpan()
            ' >> radrichtextbox-features-mail-merge-insert-new-line-in-merge-field-block_4-vb

            Dim span As Span = New Span(vbVerticalTab)
            ' << radrichtextbox-features-mail-merge-insert-new-line-in-merge-field-block_4-vb
        End Sub

        Private Sub CreateMergeFieldWithVerticalTab()
            ' >> radrichtextbox-features-mail-merge-insert-new-line-in-merge-field-block_6-vb

            Dim mergeField As MergeField = New MergeField() With {
                .PropertyPath = "JobTitle",
                .TextAfterIfNotEmpty = vbVerticalTab
            }
            ' << radrichtextbox-features-mail-merge-insert-new-line-in-merge-field-block_6-vb
        End Sub

        Private Sub CreateMergeFieldWithCarriageReturn()
            ' >> radrichtextbox-features-mail-merge-insert-new-line-in-merge-field-block_8-vb

            Dim mergeField As MergeField = New MergeField() With {
                .PropertyPath = "FirstName",
                .TextAfterIfNotEmpty = vbCrLf
            }
            ' << radrichtextbox-features-mail-merge-insert-new-line-in-merge-field-block_8-vb
        End Sub

        Private Sub InsertMergeFieldWithDocumentVariable()
            ' >> radrichtextbox-features-mail-merge-insert-new-line-in-merge-field-block_10-vb

            Dim verticalTabSymbol = vbVerticalTab
            Dim verticalTabKey = "verticalTab"
            radRichTextBox.Document.DocumentVariables.Add(verticalTabKey, verticalTabSymbol)

            Dim documentVariableField As DocumentVariableField = New DocumentVariableField()
            documentVariableField.VariableName = verticalTabKey

            Dim mergeField = New MergeField() With {
                .PropertyPath = "FirstName"
            }
            mergeField.SetPropertyValue(MergeField.TextAfterIfNotEmptyProperty, documentVariableField)

            radRichTextBox.InsertField(mergeField, FieldDisplayMode.Result)

            ' << radrichtextbox-features-mail-merge-insert-new-line-in-merge-field-block_10-vb
        End Sub

    End Class
End Namespace
