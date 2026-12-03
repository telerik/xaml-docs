Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.RichTextBox
    Public Partial Class DialogsSectionColumnsDialog
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private richTextBox As RadRichTextBox = New RadRichTextBox()

        Private Sub ShowDialogExamples()
            ' >> radrichtextbox-dialogs-section-columns-dialog-block_1-vb
            richTextBox.Commands.ShowSectionColumnsDialogCommand.Execute(Nothing)
            ' << radrichtextbox-dialogs-section-columns-dialog-block_1-vb

            ' >> radrichtextbox-dialogs-section-columns-dialog-block_2-vb
            richTextBox.ShowSectionColumnsDialog()
            ' << radrichtextbox-dialogs-section-columns-dialog-block_2-vb
        End Sub

    End Class
End Namespace
