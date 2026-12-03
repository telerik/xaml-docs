Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.RichTextBox
    Public Partial Class DialogsNotesDialog
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private richTextBox As RadRichTextBox = New RadRichTextBox()

        Private Sub ShowDialogExamples()
            ' >> radrichtextbox-dialogs-notes-dialog-block_1-vb
            richTextBox.Commands.ShowNotesDialogCommand.Execute(Nothing)
            ' << radrichtextbox-dialogs-notes-dialog-block_1-vb

            ' >> radrichtextbox-dialogs-notes-dialog-block_2-vb
            richTextBox.ShowNotesDialog()
            ' << radrichtextbox-dialogs-notes-dialog-block_2-vb
        End Sub

    End Class
End Namespace
