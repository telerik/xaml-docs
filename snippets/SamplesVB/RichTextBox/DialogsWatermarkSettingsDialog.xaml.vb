Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.RichTextBox
    Public Partial Class DialogsWatermarkSettingsDialog
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private richTextBox As RadRichTextBox = New RadRichTextBox()

        Private Sub ShowDialogExamples()
            ' >> radrichtextbox-dialogs-watermark-settings-dialog-block_1-vb
            richTextBox.Commands.ShowWatermarkSettingsDialogCommand.Execute(Nothing)
            ' << radrichtextbox-dialogs-watermark-settings-dialog-block_1-vb

            ' >> radrichtextbox-dialogs-watermark-settings-dialog-block_2-vb
            richTextBox.ShowWatermarkSettingsDialog()
            ' << radrichtextbox-dialogs-watermark-settings-dialog-block_2-vb
        End Sub

    End Class
End Namespace
