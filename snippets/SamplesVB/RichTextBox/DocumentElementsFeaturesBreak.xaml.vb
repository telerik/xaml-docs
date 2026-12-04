Imports Telerik.Windows.Controls
Imports System.Windows
Imports Telerik.Windows.Documents.Model

Namespace WpfApplication.SamplesCS.RichTextBox
    Public Partial Class DocumentElementsFeaturesBreak
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private richTextBox As RadRichTextBox = New RadRichTextBox()

        Private Sub InsertBreak()
            ' >> radrichtextbox-document-elements-features-break-block_2-vb
            ' inserting a break in the Section object directly
            Dim section As Section = New Section()
            Dim paragraph As Paragraph = New Paragraph()
            Dim br As Break = New Break(BreakType.PageBreak)
            paragraph.Inlines.Add(br)
            section.Blocks.Add(paragraph)

            ' inserting a break at the caret position using RadDocumentEditor
            Dim editor = New RadDocumentEditor(richTextBox.Document)
            editor.InsertPageBreak()
            ' << radrichtextbox-document-elements-features-break-block_2-vb

            ' >> radrichtextbox-document-elements-features-break-block_3-vb
            br.BreakType = BreakType.LineBreak
            ' << radrichtextbox-document-elements-features-break-block_3-vb
        End Sub

    End Class
End Namespace
