Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.RichTextBox
    Public Partial Class DialogsInsertSymbolDialog
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private richTextBox As RadRichTextBox = New RadRichTextBox()

        Private Sub ShowDialogExamples()
            ' >> radrichtextbox-dialogs-insert-symbol-dialog-block_1-vb
            richTextBox.Commands.ShowInsertSymbolWindowCommand.Execute(Nothing)
            ' << radrichtextbox-dialogs-insert-symbol-dialog-block_1-vb

            ' >> radrichtextbox-dialogs-insert-symbol-dialog-block_2-vb
            richTextBox.ShowInsertSymbolWindow()
            ' << radrichtextbox-dialogs-insert-symbol-dialog-block_2-vb
        End Sub

    End Class
End Namespace
