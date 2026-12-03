Imports Telerik.Windows.Controls
Imports System.Windows

Imports Telerik.Windows.Documents.Model
Imports Telerik.Windows.Documents.Layout

Imports Telerik.Windows.Documents
Imports Telerik.Documents.Model

Namespace WpfApplication.SamplesCS.RichTextBox
    Public Partial Class DocumentElementsFeaturesSection
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub ConfigureSection()
            Dim radDocument As RadDocument = New RadDocument()
            ' >> radrichtextbox-document-elements-features-section-block_1-vb
            Dim section As Section = New Section()
            radRichTextBox.Document.Sections.Add(section)
            ' << radrichtextbox-document-elements-features-section-block_1-vb

            ' >> radrichtextbox-document-elements-features-section-block_2-vb
            radRichTextBox.InsertSectionBreak(SectionBreakType.NextPage)
            ' << radrichtextbox-document-elements-features-section-block_2-vb

            ' >> radrichtextbox-document-elements-features-section-block_3-vb
            'When creating a Section programmatically
            section.PageMargin = New Padding(40, 40, 30, 30)

            'When the section has already been added to the document
            editor.ChangeSectionPageMargin(New Padding(40, 40, 30, 30))
            ' << radrichtextbox-document-elements-features-section-block_3-vb

            ' >> radrichtextbox-document-elements-features-section-block_4-vb
            'When creating a Section programmatically
            section.PageOrientation = PageOrientation.Landscape

            'When the section has already been added to the document
            editor.ChangeSectionPageOrientation(PageOrientation.Landscape)
            ' << radrichtextbox-document-elements-features-section-block_4-vb

            ' >> radrichtextbox-document-elements-features-section-block_5-vb
            'When creating a Section programmatically
            section.PageSize = PaperTypeConverter.ToSize(PaperTypes.A4)

            'When the section has already been added to the document
            editor.ChangeSectionPageSize(PaperTypeConverter.ToSize(PaperTypes.A4))
            ' << radrichtextbox-document-elements-features-section-block_5-vb

            ' >> radrichtextbox-document-elements-features-section-block_6-vb
            Dim header As Header = New Header() With {
                        .Body = radDocument,
                        .IsLinkedToPrevious = False
                    }
            ' << radrichtextbox-document-elements-features-section-block_6-vb

            ' >> radrichtextbox-document-elements-features-section-block_7-vb
            section.Headers.First = header
            ' << radrichtextbox-document-elements-features-section-block_7-vb

            ' >> radrichtextbox-document-elements-features-section-block_8-vb

            editor.UpdateHeader(editor.Document.Sections.First, HeaderFooterType.First, header)
            ' << radrichtextbox-document-elements-features-section-block_8-vb
        End Sub


        Private Sub CreateSectionWithParagraph()
            ' >> radrichtextbox-document-elements-features-section-block_9-vb
            Dim section As Section = New Section()
            Dim paragraph As Paragraph = New Paragraph()
            section.Blocks.Add(paragraph)
            ' << radrichtextbox-document-elements-features-section-block_9-vb
        End Sub


        Private Sub InsertParagraph()
            ' >> radrichtextbox-document-elements-features-section-block_10-vb
            radRichTextBox.InsertParagraph()
            ' << radrichtextbox-document-elements-features-section-block_10-vb
        End Sub


        Private radRichTextBox As RadRichTextBox = New RadRichTextBox()
        Private ReadOnly Property editor As RadRichTextBox
            Get
                Return radRichTextBox
            End Get
        End Property

    End Class
End Namespace
