Imports System.Windows
Imports Telerik.Windows.Documents.FormatProviders.Pdf

Namespace WpfApplication.SamplesCS.RichTextBox
    Public Partial Class ImportExportPdfSettings
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub ConfigurePdfExport()
            ' >> radrichtextbox-import-export-pdf-settings-block_1-vb
            Dim pdfExportSettings As PdfExportSettings = New PdfExportSettings()
            pdfExportSettings.ContentsDeflaterCompressionLevel = 9
            pdfExportSettings.DrawPageBodyBackground = False

            Dim pdfFormatProvider As PdfFormatProvider = New PdfFormatProvider()
            pdfFormatProvider.ExportSettings = pdfExportSettings
            ' << radrichtextbox-import-export-pdf-settings-block_1-vb
        End Sub

    End Class
End Namespace
