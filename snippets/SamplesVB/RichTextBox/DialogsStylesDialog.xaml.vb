Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.RichTextBox
    Public Partial Class DialogsStylesDialog
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private richTextBox As RadRichTextBox = New RadRichTextBox()

        Private Sub ShowDialogExamples()
            ' >> radrichtextbox-dialogs-styles-dialog-block_1-vb
            richTextBox.Commands.ShowManageStylesDialogCommand.Execute(Nothing)
            ' << radrichtextbox-dialogs-styles-dialog-block_1-vb

            ' >> radrichtextbox-dialogs-styles-dialog-block_2-vb
            richTextBox.ShowManageStylesDialog()
            ' << radrichtextbox-dialogs-styles-dialog-block_2-vb
        End Sub

    End Class
End Namespace
