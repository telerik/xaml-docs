Imports Telerik.Windows.Controls
Imports System.Windows
Imports Telerik.Windows.Documents.Model
Imports Telerik.Windows.Documents.Model.Fields

Namespace WpfApplication.SamplesCS.RichTextBox
    Public Partial Class FeaturesReferencesCrossReference
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private ReadOnly radRichTextBox As RadRichTextBox = New RadRichTextBox()

        ' >> radrichtextbox-features-references-cross-reference-block_1-vb
        ' << radrichtextbox-features-references-cross-reference-block_1-vb
        Public Sub InsertCrossReferenceToBookmark(bookmarkName As String, contentType As ReferenceContentType, insertAsHyperlink As Boolean)
            radRichTextBox.InsertCrossReferenceToBookmark(bookmarkName, contentType, insertAsHyperlink)
        End Sub

        ' >> radrichtextbox-features-references-cross-reference-block_2-vb
        ' << radrichtextbox-features-references-cross-reference-block_2-vb
        Public Sub InsertCrossReferenceToHeading(headingParagraph As Paragraph, contentType As ReferenceContentType, insertAsHyperlink As Boolean)
            radRichTextBox.InsertCrossReferenceToHeading(headingParagraph, contentType, insertAsHyperlink)
        End Sub

        ' >> radrichtextbox-features-references-cross-reference-block_3-vb
        ' << radrichtextbox-features-references-cross-reference-block_3-vb
        Public Sub InsertCrossReferenceToCaption(captionParagraph As Paragraph, contentType As ReferenceContentType, insertAsHyperlink As Boolean)
            radRichTextBox.InsertCrossReferenceToCaption(captionParagraph, contentType, insertAsHyperlink)
        End Sub

    End Class
End Namespace
