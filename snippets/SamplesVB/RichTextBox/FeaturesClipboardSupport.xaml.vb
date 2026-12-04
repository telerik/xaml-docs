Imports Telerik.Windows.Controls
Imports System.Windows
Imports Telerik.Windows.Documents.Base
Imports Telerik.Windows.Documents.FormatProviders.Txt
Imports Telerik.Windows.Documents.Model
Imports Telerik.Windows.Documents.RichTextBoxCommands

Namespace WpfApplication.SamplesCS.RichTextBox
    Public Partial Class FeaturesClipboardSupport
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private ReadOnly radRichTextBox As RadRichTextBox = New RadRichTextBox()

        Private Sub UseClipboardCommands()
            ' >> radrichtextbox-features-clipboard-support-block_2-vb

            radRichTextBox.Copy()
            radRichTextBox.Cut()
            radRichTextBox.Paste()
            ' << radrichtextbox-features-clipboard-support-block_2-vb
        End Sub

        Private Sub RegisterTextClipboardHandler()
            ' >> radrichtextbox-features-clipboard-support-block_5-vb

            Call ClipboardEx.ClipboardHandlers.Clear()

            Dim clipboardHandler As ClipboardHandler = New ClipboardHandler()
            clipboardHandler.ClipboardDataFormat = DataFormats.Text
            clipboardHandler.DocumentFormatProvider = New TxtFormatProvider()

            ClipboardEx.ClipboardHandlers.Add(clipboardHandler)
            ' << radrichtextbox-features-clipboard-support-block_5-vb
        End Sub

        ' >> radrichtextbox-features-clipboard-support-block_6-vb

        Private Sub RadRichTextBox_CommandExecuting(sender As Object, e As CommandExecutingEventArgs)
            If TypeOf e.Command Is PasteCommand Then
                e.Cancel = True
                ' Obtain the document inside the clipboard
                Dim document As RadDocument = ClipboardEx.GetDocument().ToDocument()

                ' Change it according to your needs
                document.Selection.SelectAll()
                Dim editor As RadDocumentEditor = New RadDocumentEditor(document)
                editor.ChangeFontSize(Unit.PointToDip(12))

                ' Insert it in RadRichTextBox
                radRichTextBox.InsertFragment(New DocumentFragment(document))
            End If
        End Sub
        ' << radrichtextbox-features-clipboard-support-block_6-vb

        ' >> radrichtextbox-features-clipboard-support-block_8-vb

        Public Interface IExternalClipboard
            Function ContainsFragment() As Boolean
            Function GetFragment() As DocumentFragment
            Sub SetFragment(fragment As DocumentFragment)
        End Interface
        ' << radrichtextbox-features-clipboard-support-block_8-vb

        Private Sub ConfigureExternalClipboard()
            ' >> radrichtextbox-features-clipboard-support-block_9-vb
            'ClipboardEx.ExternalClipboard = new RichTextExternalClipboard();
            ' << radrichtextbox-features-clipboard-support-block_9-vb
        End Sub

    End Class
End Namespace
