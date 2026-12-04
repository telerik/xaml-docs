Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.RichTextBox
    Public Partial Class DialogsParagraphPropertiesDialog
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private richTextBox As RadRichTextBox = New RadRichTextBox()

        Private Sub ShowDialogExamples()
            ' >> radrichtextbox-dialogs-paragraph-properties-dialog-block_1-vb
            richTextBox.Commands.ShowParagraphPropertiesDialogCommand.Execute(Nothing)
            ' << radrichtextbox-dialogs-paragraph-properties-dialog-block_1-vb

            ' >> radrichtextbox-dialogs-paragraph-properties-dialog-block_2-vb
            richTextBox.ShowParagraphPropertiesDialog()
            ' << radrichtextbox-dialogs-paragraph-properties-dialog-block_2-vb
        End Sub

    End Class
End Namespace
