Imports Telerik.Windows.Controls
Imports System.Windows
Imports Telerik.Windows.Documents.Model
Imports Telerik.Windows.Documents.UI
Imports Telerik.Windows.Documents.UI.Layers

Namespace WpfApplication.SamplesCS.RichTextBox
    Public Partial Class FeaturesHeadersAndFooters
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private ReadOnly radRichTextBox As RadRichTextBox = New RadRichTextBox()

        Private Sub ConfigureHeadersAndFooters(radDocument As RadDocument, section As Section)
            ' >> radrichtextbox-features-headers-and-footers-block_1-vb
            Dim header As Header = New Header() With {
                .Body = radDocument,
                .IsLinkedToPrevious = False
            } 'radDocument represents the content of a Header, typically contains a few paragraphs
            ' << radrichtextbox-features-headers-and-footers-block_1-vb

            ' >> radrichtextbox-features-headers-and-footers-block_2-vb
            section.Headers.Default = header
            ' << radrichtextbox-features-headers-and-footers-block_2-vb

            ' >> radrichtextbox-features-headers-and-footers-block_3-vb
            radRichTextBox.UpdateHeader(radRichTextBox.Document.Sections.First, HeaderFooterType.Default, header)
            ' << radrichtextbox-features-headers-and-footers-block_3-vb

            ' >> radrichtextbox-features-headers-and-footers-block_4-vb
            radRichTextBox.Document.Sections.First.HasDifferentFirstPageHeaderFooter = True
            'or
            radRichTextBox.Document.HasDifferentEvenAndOddHeadersFooters = True
            ' << radrichtextbox-features-headers-and-footers-block_4-vb

            ' >> radrichtextbox-features-headers-and-footers-block_5-vb
            Dim footer As Footer = New Footer() With {
                .Body = radDocument,
                .IsLinkedToPrevious = False
            } 'radDocument is an instance of RadDocument, representing the content of the footer.
            ' << radrichtextbox-features-headers-and-footers-block_5-vb

            ' >> radrichtextbox-features-headers-and-footers-block_6-vb
            section.Footers.Default = footer
            ' << radrichtextbox-features-headers-and-footers-block_6-vb

            ' >> radrichtextbox-features-headers-and-footers-block_7-vb
            radRichTextBox.UpdateFooter(radRichTextBox.Document.Sections.First, HeaderFooterType.Default, footer)
            ' << radrichtextbox-features-headers-and-footers-block_7-vb

            ' >> radrichtextbox-features-headers-and-footers-block_8-vb
            radRichTextBox.Document.Sections.First.HasDifferentFirstPageHeaderFooter = True
            'or
            radRichTextBox.Document.HasDifferentEvenAndOddHeadersFooters = True
            ' << radrichtextbox-features-headers-and-footers-block_8-vb
        End Sub

        ' >> radrichtextbox-features-headers-and-footers-block_9-vb
        Friend Class CustomUILayerBuilder
            Inherits UILayersBuilder
            Protected Overrides Sub BuildUILayersOverride(uiLayerContainer As IUILayerContainer)
                MyBase.BuildUILayersOverride(uiLayerContainer)
                uiLayerContainer.UILayers.Remove(DefaultUILayers.HeaderFooterLayer)
            End Sub
        End Class
        ' << radrichtextbox-features-headers-and-footers-block_9-vb

        Private Sub ReplaceHeaderContents()
            ' >> radrichtextbox-features-headers-and-footers-block_10-vb
            For Each section In radRichTextBox.Document.Sections
                If Not section.Headers.Default.IsEmpty Then
                    Dim radDocument As RadDocument = New RadDocument()
                    Dim section1 As Section = New Section()
                    Dim paragraph As Paragraph = New Paragraph()
                    Dim span As Span = New Span("Default")
                    paragraph.Inlines.Add(span)
                    section.Blocks.Add(paragraph)

                    Dim document As RadDocument = New RadDocument()
                    document.Sections.Add(section1)

                    section.Headers.Default.Body = document
                End If

                If Not section.Headers.First.IsEmpty Then
                    Dim radDocument As RadDocument = New RadDocument()
                    Dim section1 As Section = New Section()
                    Dim paragraph As Paragraph = New Paragraph()
                    Dim span As Span = New Span("First")
                    paragraph.Inlines.Add(span)
                    section.Blocks.Add(paragraph)

                    Dim document As RadDocument = New RadDocument()
                    document.Sections.Add(section1)

                    section.Headers.Default.Body = document
                End If

                If Not section.Headers.Even.IsEmpty Then
                    Dim radDocument As RadDocument = New RadDocument()
                    Dim section1 As Section = New Section()
                    Dim paragraph As Paragraph = New Paragraph()
                    Dim span As Span = New Span("Even")
                    paragraph.Inlines.Add(span)
                    section.Blocks.Add(paragraph)

                    Dim document As RadDocument = New RadDocument()
                    document.Sections.Add(section1)

                    section.Headers.Default.Body = document
                End If
            Next
            ' << radrichtextbox-features-headers-and-footers-block_10-vb
        End Sub
    End Class
End Namespace
