Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.RichTextBox
    Public Partial Class DialogsProtectDocumentDialog
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private richTextBox As RadRichTextBox = New RadRichTextBox()

        Private Sub ShowDialogExamples()
            ' >> radrichtextbox-dialogs-protect-document-dialog-block_1-vb
            richTextBox.Commands.ToggleDocumentProtectionCommand.Execute()

            richTextBox.Commands.ShowChangeEditingPermissionsDialogCommand.Execute(Nothing)
            ' << radrichtextbox-dialogs-protect-document-dialog-block_1-vb

            ' >> radrichtextbox-dialogs-protect-document-dialog-block_2-vb
            richTextBox.ShowProtectDocumentDialog()

            richTextBox.ShowChangeEditingPermissionsDialog()
            ' << radrichtextbox-dialogs-protect-document-dialog-block_2-vb
        End Sub

    End Class
End Namespace
