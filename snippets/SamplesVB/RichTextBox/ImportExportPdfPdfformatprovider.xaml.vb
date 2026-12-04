Imports System.Windows
Imports System.IO
Imports Telerik.Windows.Documents.FormatProviders.Pdf
Imports Telerik.Windows.Documents.Model

Namespace WpfApplication.SamplesCS.RichTextBox
    Public Partial Class ImportExportPdfPdfformatprovider
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Function CreateRadDocument() As RadDocument
            Return New RadDocument()
        End Function

        Private Sub ExportToStream()
            ' >> radrichtextbox-import-export-pdf-pdfformatprovider-block_1-vb
            Dim provider As PdfFormatProvider = New PdfFormatProvider()
            Using output As Stream = File.OpenWrite("sample.pdf")
                Dim document As RadDocument = CreateRadDocument()
                provider.Export(document, output)
            End Using
            ' << radrichtextbox-import-export-pdf-pdfformatprovider-block_1-vb
        End Sub

    End Class
End Namespace
