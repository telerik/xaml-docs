Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.RichTextBox
    Public Partial Class DialogsImageEditorDialog
        Inherits Window
        Private richTextBox As RadRichTextBox = New RadRichTextBox()

        Public Sub New()
            Me.InitializeComponent()
            ' >> radrichtextbox-dialogs-image-editor-dialog-block_1-vb
            richTextBox.Commands.ShowImageEditorCommand.Execute(Nothing)
            ' << radrichtextbox-dialogs-image-editor-dialog-block_1-vb

            ' >> radrichtextbox-dialogs-image-editor-dialog-block_2-vb
            richTextBox.ShowImageEditorDialog()
            ' << radrichtextbox-dialogs-image-editor-dialog-block_2-vb
        End Sub
    End Class
End Namespace
