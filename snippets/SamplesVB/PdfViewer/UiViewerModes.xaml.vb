Imports System.Windows

Namespace WpfApplication.SamplesCS.PdfViewer
    Public Partial Class UiViewerModes
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
            ' >> radpdfviewer-ui-viewer-modes-block_4-vb
            Me.pdfViewer.Mode = Telerik.Windows.Documents.Fixed.UI.FixedDocumentViewerMode.TextSelection
            ' << radpdfviewer-ui-viewer-modes-block_4-vb
        End Sub



    End Class
End Namespace
