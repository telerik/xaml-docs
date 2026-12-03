Imports System.Windows

Imports Telerik.Windows.Documents.Model

Namespace WpfApplication.SamplesCS.RichTextBox
    Public Partial Class DocumentElementsFeaturesParagraph
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub CreateParagraph()
            ' >> radrichtextbox-document-elements-features-paragraph-block_3-vb
            Dim section As Section = New Section()
            Dim paragraph As Paragraph = New Paragraph()
            section.Blocks.Add(paragraph)
            Dim document As RadDocument = New RadDocument()
            document.Sections.Add(section)

            Me.radRichTextBox.Document = document
            ' << radrichtextbox-document-elements-features-paragraph-block_3-vb
        End Sub


        Private Sub CreateParagraphWithSpan()
            ' >> radrichtextbox-document-elements-features-paragraph-block_6-vb
            Dim section As Section = New Section()
            Dim paragraph As Paragraph = New Paragraph()
            Dim span As Span = New Span("Span declared in code-behind")
            paragraph.Inlines.Add(span)
            section.Blocks.Add(paragraph)
            Dim document As RadDocument = New RadDocument()
            document.Sections.Add(section)

            Me.radRichTextBox.Document = document
            ' << radrichtextbox-document-elements-features-paragraph-block_6-vb
        End Sub
    End Class
End Namespace
