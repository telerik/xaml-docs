Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.RichTextBox
    Public Partial Class DialogsFloatingBlockDialog
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private richTextBox As RadRichTextBox = New RadRichTextBox()

        Private Sub ShowDialogExamples()
            ' >> radrichtextbox-dialogs-floating-block-dialog-block_1-vb
            richTextBox.Commands.ShowFloatingBlockPropertiesDialogCommand.Execute(Nothing)
            ' << radrichtextbox-dialogs-floating-block-dialog-block_1-vb

            ' >> radrichtextbox-dialogs-floating-block-dialog-block_2-vb
            richTextBox.ShowFloatingBlockPropertiesDialog()
            ' << radrichtextbox-dialogs-floating-block-dialog-block_2-vb
        End Sub

    End Class
End Namespace
