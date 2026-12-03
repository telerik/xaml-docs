Imports System.Windows
Imports Telerik.Windows.Documents.Model

Namespace WpfApplication.SamplesCS.RichTextBox
    Public Partial Class DocumentElementsFeaturesSpan
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub AddSpan()
            ' >> radrichtextbox-document-elements-features-span-block_3-vb
            Dim section As Section = New Section()
            Dim paragraph As Paragraph = New Paragraph()
            Dim span As Span = New Span("Span declared in code-behind")
            paragraph.Inlines.Add(span)
            section.Blocks.Add(paragraph)
            Me.radRichTextBox.Document.Sections.Add(section)
            ' << radrichtextbox-document-elements-features-span-block_3-vb
        End Sub

        Private Sub SetSpanText()
            ' >> radrichtextbox-document-elements-features-span-block_6-vb
            Dim span As Span = New Span()
            span.Text = "Thank you for choosing Telerik RadRichTextBox!"
            ' << radrichtextbox-document-elements-features-span-block_6-vb
        End Sub

    End Class
End Namespace
