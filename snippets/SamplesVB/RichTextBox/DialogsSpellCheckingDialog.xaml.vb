Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.RichTextBox
    Public Partial Class DialogsSpellCheckingDialog
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private richTextBox As RadRichTextBox = New RadRichTextBox()

        Private Sub ShowDialogExamples()
            ' >> radrichtextbox-dialogs-spell-checking-dialog-block_1-vb
            richTextBox.Commands.ShowSpellCheckingDialogCommand.Execute(Nothing)
            ' << radrichtextbox-dialogs-spell-checking-dialog-block_1-vb

            ' >> radrichtextbox-dialogs-spell-checking-dialog-block_2-vb
            richTextBox.ShowSpellCheckingDialog()
            ' << radrichtextbox-dialogs-spell-checking-dialog-block_2-vb
        End Sub

    End Class
End Namespace
