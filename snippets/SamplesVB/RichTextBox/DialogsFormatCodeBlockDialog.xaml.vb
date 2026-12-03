Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.RichTextBox
    Public Partial Class DialogsFormatCodeBlockDialog
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private richTextBox As RadRichTextBox = New RadRichTextBox()

        Private Sub ShowDialogExamples()
            ' >> radrichtextbox-dialogs-format-code-block-dialog-block_1-vb
            richTextBox.Commands.ShowCodeFormattingDialogCommand.Execute(Nothing)
            ' << radrichtextbox-dialogs-format-code-block-dialog-block_1-vb

            ' >> radrichtextbox-dialogs-format-code-block-dialog-block_2-vb
            richTextBox.ShowCodeFormattingDialog()
            ' << radrichtextbox-dialogs-format-code-block-dialog-block_2-vb
        End Sub

    End Class
End Namespace
