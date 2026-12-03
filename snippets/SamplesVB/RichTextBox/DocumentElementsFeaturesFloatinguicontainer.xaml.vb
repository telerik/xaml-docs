Imports Telerik.Windows.Controls
Imports System.Windows

Imports Telerik.Windows.Documents.Model

Namespace WpfApplication.SamplesCS.RichTextBox
    Public Partial Class DocumentElementsFeaturesFloatinguicontainer
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub InsertFloatingContainer()
            ' >> radrichtextbox-document-elements-features-floatinguicontainer-block_1-vb
            Dim radButton As RadButton = New RadButton() With {
        .Content = "Hello",
        .Width = 200,
        .Height = 40
    }

            Dim floatingContainer As FloatingUIContainer = New FloatingUIContainer(radButton, New Size(radButton.Width, radButton.Height))

            radRichTextBox.InsertInline(floatingContainer)
            ' << radrichtextbox-document-elements-features-floatinguicontainer-block_1-vb
        End Sub


        Private radRichTextBox As RadRichTextBox = New RadRichTextBox()

    End Class
End Namespace
