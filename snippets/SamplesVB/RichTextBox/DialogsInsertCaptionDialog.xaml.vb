Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.RichTextBox
    Public Partial Class DialogsInsertCaptionDialog
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private richTextBox As RadRichTextBox = New RadRichTextBox()

        Private Sub ShowDialogExamples()
            ' >> radrichtextbox-dialogs-insert-caption-dialog-block_1-vb
            richTextBox.Commands.ShowInsertCaptionDialogCommand.Execute(Nothing)
            ' << radrichtextbox-dialogs-insert-caption-dialog-block_1-vb

            ' >> radrichtextbox-dialogs-insert-caption-dialog-block_2-vb
            richTextBox.ShowInsertCaptionDialog()
            ' << radrichtextbox-dialogs-insert-caption-dialog-block_2-vb
        End Sub

    End Class
End Namespace
