Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.PdfViewer
    Public Partial Class ZoomInOrOutARadfixeddocument
        Inherits Window
        Private pdfViewer As RadPdfViewer
        Public Sub New()
            Me.InitializeComponent()
            ' >> radpdfviewer-zoom-in-or-out-a-radfixeddocument-block_1-vb
            pdfViewer.ScaleFactor = 2
            ' << radpdfviewer-zoom-in-or-out-a-radfixeddocument-block_1-vb

            ' >> radpdfviewer-zoom-in-or-out-a-radfixeddocument-block_2-vb
            pdfViewer.ScaleFactor = 0.5
            ' << radpdfviewer-zoom-in-or-out-a-radfixeddocument-block_2-vb
        End Sub



    End Class
End Namespace
