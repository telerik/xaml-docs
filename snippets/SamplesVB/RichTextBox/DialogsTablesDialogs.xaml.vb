Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.RichTextBox
    Public Partial Class DialogsTablesDialogs
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private richTextBox As RadRichTextBox = New RadRichTextBox()

        Private Sub ShowDialogExamples()
            ' >> radrichtextbox-dialogs-tables-dialogs-block_1-vb
            richTextBox.Commands.ShowTablePropertiesDialogCommand.Execute(Nothing)
            ' << radrichtextbox-dialogs-tables-dialogs-block_1-vb

            ' >> radrichtextbox-dialogs-tables-dialogs-block_2-vb
            richTextBox.ShowInsertTableDialog()
            ' << radrichtextbox-dialogs-tables-dialogs-block_2-vb
        End Sub
    End Class
End Namespace
