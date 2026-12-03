Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.RichTextBox
    Public Partial Class DialogsBibliographicSourcesDialog
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private richTextBox As RadRichTextBox = New RadRichTextBox()

        Private Sub ShowDialogExamples()
            ' >> radrichtextbox-dialogs-bibliographic-sources-dialog-block_1-vb
            richTextBox.Commands.ShowManageBibliographicSourcesDialogCommand.Execute(Nothing)
            ' << radrichtextbox-dialogs-bibliographic-sources-dialog-block_1-vb

            ' >> radrichtextbox-dialogs-bibliographic-sources-dialog-block_2-vb
            richTextBox.ShowAddNewBibliographicSourceDialog()
            ' << radrichtextbox-dialogs-bibliographic-sources-dialog-block_2-vb
        End Sub

    End Class
End Namespace
