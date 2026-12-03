Imports System.Windows
Imports Telerik.Documents.Spreadsheet.Model
Imports Telerik.Documents.Model

Namespace WpfApplication.SamplesCS.Spreadsheet
    Public Partial Class BreakingChanges
        Inherits Window
        Private workbook As Workbook

        Public Sub New()
            Me.InitializeComponent()
            ' >> radspreadsheet-breaking-changes-block_1-vb
            For Each worksheet In workbook.Worksheets
                worksheet.WorksheetPageSetup.PaperType = PaperTypes.A4
            Next
            ' << radspreadsheet-breaking-changes-block_1-vb
        End Sub



    End Class
End Namespace
