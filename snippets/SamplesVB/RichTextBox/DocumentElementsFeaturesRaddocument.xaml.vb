Imports System.Windows
Imports System

Imports System.IO
Imports Telerik.Windows.Documents.Model

Imports Telerik.Windows.Documents

Namespace WpfApplication.SamplesCS.RichTextBox
    Public Partial Class DocumentElementsFeaturesRaddocument
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub AddSection()
            ' >> radrichtextbox-document-elements-features-raddocument-block_3-vb
            Dim section As Section = New Section()
            Me.radRichTextBox.Document.Sections.Add(section)
            ' << radrichtextbox-document-elements-features-raddocument-block_3-vb
        End Sub


        Private Sub InsertSectionBreak()
            ' >> radrichtextbox-document-elements-features-raddocument-block_5-vb
            Me.radRichTextBox.InsertSectionBreak(SectionBreakType.NextPage)
            ' << radrichtextbox-document-elements-features-raddocument-block_5-vb
        End Sub


        Private Sub CreateDocument()
            ' >> radrichtextbox-document-elements-features-raddocument-block_7-vb
            Dim document As RadDocument = New RadDocument()
            Dim section As Section = New Section()

            Dim paragraph1 As Paragraph = New Paragraph()
            Dim stream As Stream = Application.GetResourceStream(New Uri("/RadRichTextBox-Getting-Started;component/Images/RadRichTextBox.png", UriKind.RelativeOrAbsolute)).Stream
            Dim size As Size = New Size(236, 50)
            Dim imageInline As ImageInline = New ImageInline(stream, size, "png")
            paragraph1.Inlines.Add(imageInline)
            section.Blocks.Add(paragraph1)

            Dim paragraph2 As Paragraph = New Paragraph()
            paragraph2.TextAlignment = Layout.RadTextAlignment.Center
            Dim span1 As Span = New Span("Thank you for choosing Telerik")
            paragraph2.Inlines.Add(span1)

            Dim span2 As Span = New Span()
            span2.Text = " RadRichTextBox!"
            span2.FontWeight = FontWeights.Bold
            paragraph2.Inlines.Add(span2)
            section.Blocks.Add(paragraph2)

            Dim paragraph3 As Paragraph = New Paragraph()
            Dim span3 As Span = New Span("RadRichTextBox")
            span3.FontWeight = FontWeights.Bold
            paragraph3.Inlines.Add(span3)

            Dim span4 As Span = New Span(" is a control that is able to display and edit rich-text content including formatted text arranged in pages, paragraphs, spans (runs) etc.")
            paragraph3.Inlines.Add(span4)
            section.Blocks.Add(paragraph3)

            document.Sections.Add(section)

            Me.radRichTextBox.Document = document
            ' << radrichtextbox-document-elements-features-raddocument-block_7-vb
        End Sub


    End Class
End Namespace
