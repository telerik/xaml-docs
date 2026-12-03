Imports System.Windows
Imports System

Imports System.IO
Imports Microsoft.Win32
Imports Telerik.Windows.Documents.Model

Namespace WpfApplication.SamplesCS.RichTextBox
    Public Partial Class DocumentElementsFeaturesInlineimage
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub CreateDocumentWithImage()
            ' >> radrichtextbox-document-elements-features-inlineimage-block_3-vb
            Dim section As Section = New Section()
            Dim paragraph As Paragraph = New Paragraph()
            Dim stream As Stream = Application.GetResourceStream(New Uri("/Help.RadRichTextBoxSamples;component/Demos/Images/RadRichTextBox.png", UriKind.RelativeOrAbsolute)).Stream
            Dim size As Size = New Size(236, 50)
            Dim image As ImageInline = New ImageInline(stream, size, "png")
            paragraph.Inlines.Add(image)
            section.Children.Add(paragraph)
            Me.radRichTextBox.Document.Sections.Add(section)
            ' << radrichtextbox-document-elements-features-inlineimage-block_3-vb
        End Sub


        ' >> radrichtextbox-document-elements-features-inlineimage-block_6-vb

        Private Sub ImageButton_Click(sender As Object, e As RoutedEventArgs)
            Dim openDialog As OpenFileDialog = New OpenFileDialog()
            openDialog.Filter = "Images|*.jpg;*.png"
            openDialog.Multiselect = False
            Dim dialogResult As Boolean? = openDialog.ShowDialog()
            If dialogResult = True Then
                Dim stream As Stream = openDialog.OpenFile()
                Dim extension = Path.GetExtension(openDialog.FileName)
                Me.radRichTextBox.InsertImage(stream, extension)
            End If
        End Sub
        ' << radrichtextbox-document-elements-features-inlineimage-block_6-vb

    End Class
End Namespace
