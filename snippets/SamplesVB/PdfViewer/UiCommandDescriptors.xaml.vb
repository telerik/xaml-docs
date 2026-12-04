Imports Telerik.Windows.Controls
Imports System.Windows
Imports Telerik.Windows.Documents.Commands
Imports Telerik.Windows.Documents.Commands.Descriptors

Namespace WpfApplication.SamplesCS.PdfViewer
    Public Partial Class UiCommandDescriptors
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radpdfviewer-ui-command-descriptors-block_1-vb
        Public Class FitToWidthCommand
            Inherits FixedDocumentViewerCommandBase
            Private Const PageMargin As Double = 20

            Public Sub New(fixedDocumentViewerBase As FixedDocumentViewerBase)
                MyBase.New(fixedDocumentViewerBase)
            End Sub

            Public Overrides Sub Execute(parameter As Object)
                Dim width = Viewer.ActualWidth - 2 * PageMargin
                Dim pageWidth = Viewer.CurrentPage.Size.Width
                Viewer.ScaleFactor = width / pageWidth
            End Sub
        End Class
        ' << radpdfviewer-ui-command-descriptors-block_1-vb

        ' >> radpdfviewer-ui-command-descriptors-block_3-vb
        Public Class CustomCommandDescriptors
            Inherits DefaultCommandDescriptors
            Private ReadOnly fitToWidthCommandDescriptorField As CommandDescriptor

            Public ReadOnly Property FitToWidthCommandDescriptor As CommandDescriptor
                Get
                    Return fitToWidthCommandDescriptorField
                End Get
            End Property

            Public Sub New(fixedDocumentViewerBase As FixedDocumentViewerBase)
                MyBase.New(fixedDocumentViewerBase)
                fitToWidthCommandDescriptorField = New CommandDescriptor(New FitToWidthCommand(fixedDocumentViewerBase))
            End Sub
        End Class
        ' << radpdfviewer-ui-command-descriptors-block_3-vb

        Private viewer As RadPdfViewer
        Private customCommandDescriptorsField As CustomCommandDescriptors

        Private Sub test5()
            ' >> radpdfviewer-ui-command-descriptors-block_5-vb
            customCommandDescriptorsField = New CustomCommandDescriptors(viewer)
            ' << radpdfviewer-ui-command-descriptors-block_5-vb
        End Sub


    End Class
End Namespace
