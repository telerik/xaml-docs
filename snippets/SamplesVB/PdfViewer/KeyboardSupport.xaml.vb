Imports System.Collections.Generic
Imports System.Windows
Imports System.Windows.Input
Imports Telerik.Windows.Controls

Namespace WpfApplication.SamplesCS.PdfViewer
    Public Partial Class KeyboardSupport
        Inherits Window
        Private pdfViewer As RadPdfViewer
        Public Sub New()
            Me.InitializeComponent()
            ' >> radpdfviewer-keyboard-support-block_2-vb
            pdfViewer.ClearDocument()
            pdfViewer.KeyBindings.Add(New KeyBinding(pdfViewer.CommandDescriptors.PageUpCommandDescriptor.Command, New KeyGesture(Key.PageUp)))
            pdfViewer.KeyBindings.RegisterCommandDescriptor(pdfViewer.CommandDescriptors.PageDownCommandDescriptor, Key.PageDown)
            ' << radpdfviewer-keyboard-support-block_2-vb

        End Sub
        ' >> radpdfviewer-keyboard-support-block_1-vb
        Public Sub Clear()
        End Sub                                               'Clears the collection

        Public Sub SetInputBindings(inputBindings As InputBindingCollection)
        End Sub 'Clears the current KeyBindings and sets the new ones.
        Public Sub Add(inputBinding As InputBinding)
        End Sub
        Public Sub AddRange(inputBindings As IEnumerable(Of InputBinding))
        End Sub
        Public Sub RegisterCommand(command As ICommand, key As Key, Optional modifierKeys As ModifierKeys = ModifierKeys.None, Optional commandParameter As Object = Nothing)
        End Sub
        ' << radpdfviewer-keyboard-support-block_1-vb
    End Class
End Namespace
