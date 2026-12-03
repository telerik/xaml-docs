Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.RichTextBox
    Public Partial Class DialogsLineNumberingDialog
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private richTextBox As RadRichTextBox = New RadRichTextBox()

        Private Sub ShowDialogExamples()
            ' >> radrichtextbox-dialogs-line-numbering-dialog-block_1-vb
            richTextBox.Commands.ShowLineNumberingDialogCommand.Execute(Nothing)
            ' << radrichtextbox-dialogs-line-numbering-dialog-block_1-vb

            ' >> radrichtextbox-dialogs-line-numbering-dialog-block_2-vb
            richTextBox.ShowLineNumberingDialog()
            ' << radrichtextbox-dialogs-line-numbering-dialog-block_2-vb
        End Sub

    End Class
End Namespace
