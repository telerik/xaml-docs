Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.RichTextBox
    Public Partial Class DialogsCrossReferenceDialog
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private richTextBox As RadRichTextBox = New RadRichTextBox()

        Private Sub ShowDialogExamples()
            ' >> radrichtextbox-dialogs-cross-reference-dialog-block_1-vb
            richTextBox.Commands.ShowInsertCrossReferenceWindowCommand.Execute(Nothing)
            ' << radrichtextbox-dialogs-cross-reference-dialog-block_1-vb

            ' >> radrichtextbox-dialogs-cross-reference-dialog-block_2-vb
            richTextBox.ShowInsertCrossReferenceWindow()
            ' << radrichtextbox-dialogs-cross-reference-dialog-block_2-vb
        End Sub

    End Class
End Namespace
