Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.RichTextBox
    Public Partial Class DialogsFontPropertiesDialog
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private richTextBox As RadRichTextBox = New RadRichTextBox()

        Private Sub ShowDialogExamples()
            ' >> radrichtextbox-dialogs-font-properties-dialog-block_1-vb
            richTextBox.Commands.ShowFontPropertiesDialogCommand.Execute(Nothing)
            ' << radrichtextbox-dialogs-font-properties-dialog-block_1-vb

            ' >> radrichtextbox-dialogs-font-properties-dialog-block_2-vb
            richTextBox.ShowFontPropertiesDialog()
            ' << radrichtextbox-dialogs-font-properties-dialog-block_2-vb
        End Sub

    End Class
End Namespace
