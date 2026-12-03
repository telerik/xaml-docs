Imports System.Windows
Imports Telerik.Windows.Controls
Imports Telerik.Windows.Documents.UI

Namespace WpfApplication.SamplesCS.PdfViewer
    Public Partial Class UiRotation
        Inherits Window
        Private pdfViewer As RadPdfViewer
        Public Sub New()
            Me.InitializeComponent()
            ' >> radpdfviewer-ui-rotation-block_2-vb
            pdfViewer.SetRotationAngle(RotationAngle.Degrees180)
            ' << radpdfviewer-ui-rotation-block_2-vb

            ' >> radpdfviewer-ui-rotation-block_3-vb
            Dim currentAngle = pdfViewer.RotationAngle
            ' << radpdfviewer-ui-rotation-block_3-vb
        End Sub



    End Class
End Namespace
