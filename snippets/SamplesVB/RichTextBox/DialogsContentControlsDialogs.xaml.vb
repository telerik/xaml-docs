Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.RichTextBox
    Public Partial Class DialogsContentControlsDialogs
        Inherits Window
        Private richTextBox As RadRichTextBox = New RadRichTextBox()

        Public Sub New()
            Me.InitializeComponent()

            ' >> radrichtextbox-dialogs-content-controls-dialogs-block_1-vb
            richTextBox.Commands.ShowContentControlPropertiesDialogCommand.Execute(Nothing)
            ' << radrichtextbox-dialogs-content-controls-dialogs-block_1-vb
        End Sub
    End Class
End Namespace
