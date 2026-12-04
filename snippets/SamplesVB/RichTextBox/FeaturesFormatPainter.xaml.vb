Imports Telerik.Windows.Controls
Imports System.Windows
Imports Telerik.Windows.Documents

Namespace WpfApplication.SamplesCS.RichTextBox
    Public Partial Class FeaturesFormatPainter
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private ReadOnly radRichTextBox As RadRichTextBox = New RadRichTextBox()

        Private Sub CopyAndPasteFormatting()
            ' >> radrichtextbox-features-format-painter-block_1-vb

            radRichTextBox.CopyFormatting()

            Dim start As DocumentPosition = New DocumentPosition(radRichTextBox.Document.CaretPosition)
            Dim [end] As DocumentPosition = New DocumentPosition(start)

            start.MoveToFirstPositionInDocument()
            [end].MoveToEndOfDocumentElement(start.GetCurrentParagraphBox().AssociatedParagraph)

            radRichTextBox.Document.Selection.SetSelectionStart(start)
            radRichTextBox.Document.Selection.AddSelectionEnd([end])

            radRichTextBox.PasteFormatting()
            ' << radrichtextbox-features-format-painter-block_1-vb
        End Sub

    End Class
End Namespace
