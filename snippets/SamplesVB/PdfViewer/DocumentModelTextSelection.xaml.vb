Imports System
Imports System.Windows
Imports Telerik.Documents.Fixed.Text
Imports Telerik.Windows.Controls

Namespace WpfApplication.SamplesCS.PdfViewer
    Public Partial Class DocumentModelTextSelection
        Inherits Window
        Private pdfViewer As RadPdfViewer
        Public Sub New()
            Me.InitializeComponent()
            ' >> radpdfviewer-document-model-text-selection-block_1-vb
            pdfViewer.Mode = Telerik.Windows.Documents.Fixed.UI.FixedDocumentViewerMode.TextSelection
            ' << radpdfviewer-document-model-text-selection-block_1-vb

            ' >> radpdfviewer-document-model-text-selection-block_2-vb
            Dim start As TextPosition = New TextPosition(pdfViewer.Document.CaretPosition)
            start.MoveToCurrentWordStart()
            Dim [end] As TextPosition = New TextPosition(pdfViewer.Document.CaretPosition)
            [end].MoveToCurrentWordEnd()
            pdfViewer.Document.Selection.SetSelection(start, [end])
            Call MessageBox.Show(pdfViewer.Document.Selection.GetSelectedText())
            ' << radpdfviewer-document-model-text-selection-block_2-vb

            ' >> radpdfviewer-document-model-text-selection-block_3-vb
            AddHandler pdfViewer.Document.Selection.SelectionChanged, AddressOf Selection_SelectionChanged
            ' << radpdfviewer-document-model-text-selection-block_3-vb
        End Sub

        Private Sub Selection_SelectionChanged(sender As Object, e As EventArgs)
            Throw New NotImplementedException()
        End Sub
    End Class
End Namespace
