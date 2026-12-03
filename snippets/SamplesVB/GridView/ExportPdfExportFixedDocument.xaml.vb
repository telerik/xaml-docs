Imports Telerik.Windows.Controls
Imports System.Windows
Imports Microsoft.Win32
Imports Telerik.Documents.Fixed.Model
Imports Telerik.Documents.Fixed.FormatProviders.Pdf

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class ExportPdfExportFixedDocument
        Inherits Window
        Private clubsGrid As RadGridView

        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radgridview-export-pdf-export-fixed-document-example_1_export_radgridview_to_a_radfixeddocument_and_rotate_the_page_90_degrees-vb
        Private Sub Button_Click(sender As Object, e As RoutedEventArgs)
            'Instantiate the RadFixedDocument object
            Dim fixedDoc As RadFixedDocument = clubsGrid.ExportToRadFixedDocument()

            'Modify the RadFixedDocument object
            For Each page In fixedDoc.Pages
                Dim actualPage = TryCast(page, RadFixedPage)
                actualPage.Rotation = Data.Rotation.Rotate90
            Next

            'Export the RadFixedDocument to a PDF file
            Dim dialog As SaveFileDialog = New SaveFileDialog()
            dialog.DefaultExt = "*.pdf"

            If dialog.ShowDialog() = True Then

                Dim provider = New PdfFormatProvider()
                Using output = dialog.OpenFile()
                    provider.Export(fixedDoc, output, Nothing)
                End Using
            End If
        End Sub
        ' << radgridview-export-pdf-export-fixed-document-example_1_export_radgridview_to_a_radfixeddocument_and_rotate_the_page_90_degrees-vb
    End Class
End Namespace
