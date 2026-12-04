Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.RichTextBox
    Public Partial Class DialogsFindReplaceDialog
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private richTextBox As RadRichTextBox = New RadRichTextBox()

        Private Sub ShowDialogExamples()
            ' >> radrichtextbox-dialogs-find-replace-dialog-block_1-vb
            richTextBox.Commands.ShowFindReplaceDialogCommand.Execute(Nothing)
            ' << radrichtextbox-dialogs-find-replace-dialog-block_1-vb

            ' >> radrichtextbox-dialogs-find-replace-dialog-block_2-vb
            richTextBox.ShowFindReplaceDialog()
            ' << radrichtextbox-dialogs-find-replace-dialog-block_2-vb
        End Sub
    End Class
End Namespace
