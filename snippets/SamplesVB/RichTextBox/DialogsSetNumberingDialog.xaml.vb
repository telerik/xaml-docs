Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.RichTextBox
    Public Partial Class DialogsSetNumberingDialog
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private richTextBox As RadRichTextBox = New RadRichTextBox()

        Private Sub ShowDialogExamples()
            ' >> radrichtextbox-dialogs-set-numbering-dialog-block_1-vb
            richTextBox.Commands.ShowSetNumberingValueDialogCommand.Execute(Nothing)
            ' << radrichtextbox-dialogs-set-numbering-dialog-block_1-vb

            ' >> radrichtextbox-dialogs-set-numbering-dialog-block_2-vb
            richTextBox.ShowSetNumberingValueDialog()
            ' << radrichtextbox-dialogs-set-numbering-dialog-block_2-vb
        End Sub

    End Class
End Namespace
