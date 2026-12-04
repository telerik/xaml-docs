Imports System.Windows
Imports Telerik.Documents.Spreadsheet.FormatProviders.OpenXml.Xlsx
Imports System.IO

Namespace WpfApplication.SamplesCS.Spreadsheet
    Public Partial Class ImportExport
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub Block5Method()
            ' >> radspreadsheet-import-export-block_5-vb

            Me.radSpreadsheet.FormatProviders.Add(New Telerik.Documents.Spreadsheet.FormatProviders.TextBased.Txt.TxtFormatProvider())
            Me.radSpreadsheet.FormatProviders.Add(New Telerik.Documents.Spreadsheet.FormatProviders.TextBased.Csv.CsvFormatProvider())
            Me.radSpreadsheet.FormatProviders.Add(New Telerik.Documents.Spreadsheet.FormatProviders.Pdf.PdfFormatProvider())
            Me.radSpreadsheet.FormatProviders.Add(New XlsxFormatProvider())
            ' << radspreadsheet-import-export-block_5-vb
        End Sub

        Private Sub Block6Method(fileName As String)
            ' >> radspreadsheet-import-export-block_6-vb

            Dim formatProvider As XlsxFormatProvider = New XlsxFormatProvider()

            Using input As Stream = New FileStream(fileName, FileMode.Open)
                Me.radSpreadsheet.Workbook = formatProvider.Import(input, Nothing)
            End Using
            ' << radspreadsheet-import-export-block_6-vb
        End Sub

        Private Sub Block7Method(fileName As String)
            ' >> radspreadsheet-import-export-block_7-vb

            Dim formatProvider As XlsxFormatProvider = New XlsxFormatProvider()

            Using output As Stream = New FileStream(fileName, FileMode.Create)
                formatProvider.Export(Me.radSpreadsheet.Workbook, output, Nothing)
            End Using
            ' << radspreadsheet-import-export-block_7-vb
        End Sub
    End Class
End Namespace
