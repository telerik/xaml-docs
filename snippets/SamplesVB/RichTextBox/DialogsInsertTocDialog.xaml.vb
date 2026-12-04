Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.RichTextBox
    Public Partial Class DialogsInsertTocDialog
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private richTextBox As RadRichTextBox = New RadRichTextBox()

        Private Sub ShowDialogExamples()
            ' >> radrichtextbox-dialogs-insert-toc-dialog-block_1-vb
            richTextBox.Commands.ShowInsertTableOfContentsDialogCommand.Execute(Nothing)
            ' << radrichtextbox-dialogs-insert-toc-dialog-block_1-vb

            ' >> radrichtextbox-dialogs-insert-toc-dialog-block_2-vb
            richTextBox.ShowInsertTableOfContentsDialog()
            ' << radrichtextbox-dialogs-insert-toc-dialog-block_2-vb
        End Sub

    End Class
End Namespace
