Imports Telerik.Windows.Controls
Imports System.Windows
Imports Telerik.Windows.Documents.Fixed.Print

Namespace WpfApplication.SamplesCS.PdfViewer
    Public Partial Class Printing
        Inherits Window
        Private pdfViewer As RadPdfViewer
        Public Sub New()
            Me.InitializeComponent()
            ' >> radpdfviewer-printing-block_2-vb
            Dim settings As PrintSettings = New PrintSettings() With {
    .DocumentName = "My document",
    .PageMargins = New Thickness(50),
    .UseDefaultPrinter = True
}

            pdfViewer.Print(settings)
            ' << radpdfviewer-printing-block_2-vb
        End Sub



    End Class
End Namespace
