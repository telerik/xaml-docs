Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.RichTextBox
    Public Partial Class GettingStartedGettingStartedActiveDocumentEditor
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private radRichTextBox As RadRichTextBox = New RadRichTextBox()

        Private Sub GetActiveEditor()
            ' >> radrichtextbox-getting-started-getting-started-active-document-editor-block_1-vb
            Dim activeEditor = radRichTextBox.ActiveDocumentEditor
            ' << radrichtextbox-getting-started-getting-started-active-document-editor-block_1-vb
        End Sub

        ' >> radrichtextbox-getting-started-getting-started-active-document-editor-block_2-vb
        Private Sub Rtb_ActiveDocumentEditorChanged(sender As Object, e As Telerik.Windows.Documents.UI.ActiveDocumentEditorChangedEventArgs)
            Dim richTextBox = CType(sender, RadRichTextBox)
            If e.DocumentEditorType = Telerik.Windows.Documents.UI.DocumentEditorType.Header Then
                Dim activeEditor = CType(richTextBox.ActiveDocumentEditor, RadRichTextBox)
                AddHandler activeEditor.CommandExecuting, AddressOf ActiveEditor_CommandExecuting
            End If
        End Sub

        Private Sub ActiveEditor_CommandExecuting(sender As Object, e As Telerik.Windows.Documents.RichTextBoxCommands.CommandExecutingEventArgs)
        End Sub
        ' << radrichtextbox-getting-started-getting-started-active-document-editor-block_2-vb

    End Class
End Namespace
