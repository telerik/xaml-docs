Imports Telerik.Windows.Controls
Imports System.Windows

Imports System.IO
Imports System.Windows.Controls
Imports System.Windows.Markup
Imports System.Xml
Imports Microsoft.Win32
Imports Telerik.Windows.Documents.Model
Imports System.Runtime.CompilerServices

Namespace WpfApplication.SamplesCS.RichTextBox
    Public Partial Class DocumentElementsFeaturesInlineuicontainer
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub InsertInlineContainer()
            ' >> radrichtextbox-document-elements-features-inlineuicontainer-block_3-vb
            Dim section As Section = New Section()
            Dim paragraph As Paragraph = New Paragraph()
            Dim container As InlineUIContainer = New InlineUIContainer()
            container.UiElement = New Button()
            container.Height = 25
            container.Width = 70
            paragraph.Inlines.Add(container)
            section.Blocks.Add(paragraph)
            Me.radRichTextBox.Document.Sections.Add(section)
            ' << radrichtextbox-document-elements-features-inlineuicontainer-block_3-vb
        End Sub


        ' >> radrichtextbox-document-elements-features-inlineuicontainer-block_5-vb
        Private Shared defaultSize As Size = New Size(900, 400)
        Private Sub InsertMedia(size As Size)
            Dim ofd As OpenFileDialog = New OpenFileDialog()
            If ofd.ShowDialog() = True Then
                Dim stream As Stream = ofd.OpenFile()
                Dim media As MediaElement = New MediaElement()
                Dim container As InlineUIContainer = New InlineUIContainer() With {
    .UiElement = media
}
                If size <> Size.Empty Then
                    container.Height = size.Height
                    container.Width = size.Width
                End If
                radRichTextBox1.InsertInline(container)
            End If
        End Sub
        Private Sub buttonInsertVideo_Click(sender As Object, e As RoutedEventArgs)
            InsertMedia(defaultSize)
        End Sub
        Private Sub buttonInsertAudio_Click(sender As Object, e As RoutedEventArgs)
            InsertMedia(Size.Empty)
        End Sub
        ' << radrichtextbox-document-elements-features-inlineuicontainer-block_5-vb

        ' >> radrichtextbox-document-elements-features-inlineuicontainer-block_7-vb
        Public Class CopyableInlineUIContainer
            Inherits InlineUIContainer
            Friend Sub New()

            End Sub

            Public Sub New(uiElement As UIElement, size As Size)
                MyBase.New(uiElement, size)

            End Sub

            Public Overrides ReadOnly Property IsCopyable As Boolean
                Get
                    Return True
                End Get
            End Property

            Protected Overrides Function CreateNewElementInstance() As DocumentElement
                Return New CopyableInlineUIContainer()
            End Function

            Protected Overrides Sub CopyPropertiesFromOverride(fromElement As DocumentElement)
                Dim fromUIContainer = CType(fromElement, CopyableInlineUIContainer)
                Width = fromUIContainer.Width
                Height = fromUIContainer.Height

                Dim originalButton = CType(fromUIContainer.UiElement, Button)
                UiElement = New Button() With {
    .Width = originalButton.Width,
    .Height = originalButton.Height,
    .Content = originalButton.Content.ToString()
}
            End Sub
        End Class
        ' << radrichtextbox-document-elements-features-inlineuicontainer-block_7-vb

    End Class

    Public Module InlineUIElementExtensions
        ' >> radrichtextbox-document-elements-features-inlineuicontainer-block_9-vb
        <Extension()>
        Public Function Clone(elementToClone As UIElement) As UIElement
            If elementToClone IsNot Nothing Then
                Dim elementXaml = XamlWriter.Save(elementToClone)
                Dim stringReader As StringReader = New StringReader(elementXaml)

                Dim xmlReader As XmlReader = XmlReader.Create(stringReader, New XmlReaderSettings())
                Return CType(XamlReader.Load(xmlReader), UIElement)
            End If

            Return Nothing
        End Function
        ' << radrichtextbox-document-elements-features-inlineuicontainer-block_9-vb
    End Module

    Public Partial Class DocumentElementsFeaturesInlineuicontainer

        Private ReadOnly Property radRichTextBox1 As RadRichTextBox
            Get
                Return Me.radRichTextBox
            End Get
        End Property

    End Class
End Namespace
