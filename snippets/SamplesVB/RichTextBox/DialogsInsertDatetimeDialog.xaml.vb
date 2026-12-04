Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.RichTextBox
    Public Partial Class DialogsInsertDatetimeDialog
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private richTextBox As RadRichTextBox = New RadRichTextBox()

        Private Sub ShowDialogExamples()
            ' >> radrichtextbox-dialogs-insert-datetime-dialog-block_1-vb
            richTextBox.Commands.ShowInsertDateTimeDialogCommand.Execute(Nothing)
            ' << radrichtextbox-dialogs-insert-datetime-dialog-block_1-vb

            ' >> radrichtextbox-dialogs-insert-datetime-dialog-block_2-vb
            richTextBox.ShowInsertDateTimeDialog()
            ' << radrichtextbox-dialogs-insert-datetime-dialog-block_2-vb
        End Sub

    End Class
End Namespace
