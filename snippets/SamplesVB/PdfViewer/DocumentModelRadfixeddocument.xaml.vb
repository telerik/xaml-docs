Imports System
Imports System.IO
Imports System.Windows
Imports Telerik.Windows.Controls
Imports Telerik.Documents.Fixed.Model
Imports Telerik.Documents.Fixed.Model.Editing

Namespace WpfApplication.SamplesCS.PdfViewer
    Public Partial Class DocumentModelRadfixeddocument
        Inherits Window
        Private pdfViewer As RadPdfViewer
        Public Sub New()
            Me.InitializeComponent()
            ' >> radpdfviewer-document-model-radfixeddocument-block_2-vb

            Dim stream As Stream = Application.GetResourceStream(New Uri("PdfViewerDemo;component/SampleData/test.pdf", UriKind.Relative)).Stream

            Dim pdfFormatProvider As Telerik.Documents.Fixed.FormatProviders.Pdf.PdfFormatProvider = New Telerik.Documents.Fixed.FormatProviders.Pdf.PdfFormatProvider()
            pdfFormatProvider.ImportSettings = Telerik.Documents.Fixed.FormatProviders.Pdf.Import.PdfImportSettings.ReadOnDemand

            Dim document = pdfFormatProvider.Import(stream, Nothing)
            pdfViewer.Document = document
            ' << radpdfviewer-document-model-radfixeddocument-block_2-vb
        End Sub
        Private Sub Test1()
            ' >> radpdfviewer-document-model-radfixeddocument-block_1-vb
            Dim document As RadFixedDocument = New RadFixedDocument()
            Using editor As RadFixedDocumentEditor = New RadFixedDocumentEditor(document)
                editor.InsertRun("Hello PDF!")
            End Using

            pdfViewer.Document = document
            ' << radpdfviewer-document-model-radfixeddocument-block_1-vb
        End Sub




    End Class
End Namespace
