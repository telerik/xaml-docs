Imports System.Windows
Imports System

Imports System.IO
Imports Telerik.Windows.Documents.Model

Imports Telerik.Windows.Documents.Model.FloatingBlocks

Namespace WpfApplication.SamplesCS.RichTextBox
    Public Partial Class DocumentElementsFeaturesFloatingimage
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radrichtextbox-document-elements-features-floatingimage-block_3-vb

        Private Function CreateFloatingImageBlock() As FloatingImageBlock
            Dim stream As Stream = Application.GetResourceStream(New Uri("/Help.RadRichTextBoxSamples;component/Demos/Images/RadRichTextBox.png", UriKind.RelativeOrAbsolute)).Stream
            Dim size As Size = New Size(236, 50)
            Dim image As ImageInline = New ImageInline(stream, size, "png")

            Dim floatingBlock As FloatingImageBlock = New FloatingImageBlock()
            floatingBlock.ImageInline = image
            floatingBlock.HorizontalPosition = New FloatingBlockHorizontalPosition(HorizontalRelativeFrom.Paragraph, 120)

            Return floatingBlock
        End Function
        ' << radrichtextbox-document-elements-features-floatingimage-block_3-vb

        Private Sub CreateDocumentWithFloatingImage()
            ' >> radrichtextbox-document-elements-features-floatingimage-block_5-vb

            Dim section As Section = New Section()
            Dim paragraph As Paragraph = New Paragraph()
            paragraph.Inlines.Add(CreateFloatingImageBlock())
            section.Children.Add(paragraph)

            Dim document As RadDocument = New RadDocument()
            document.Sections.Add(section)
            Me.radRichTextBox.Document = document
            ' << radrichtextbox-document-elements-features-floatingimage-block_5-vb
        End Sub

        Private Sub InsertFloatingImage()
            ' >> radrichtextbox-document-elements-features-floatingimage-block_7-vb

            Dim floatingBlock As FloatingImageBlock = CreateFloatingImageBlock()
            Me.radRichTextBox.InsertInline(floatingBlock)
            ' << radrichtextbox-document-elements-features-floatingimage-block_7-vb
        End Sub
    End Class
End Namespace
