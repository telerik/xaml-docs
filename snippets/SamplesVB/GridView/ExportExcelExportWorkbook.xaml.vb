Imports Telerik.Windows.Controls
Imports System.Windows
Imports Telerik.Documents.Spreadsheet.Model
Imports Telerik.Documents.Common.Model
Imports Telerik.Documents.Spreadsheet.Utilities
Imports Microsoft.Win32
Imports System.Windows.Media
Imports Telerik.Documents.Spreadsheet.FormatProviders.OpenXml.Xlsx

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class ExportExcelExportWorkbook
        Inherits Window
        Private clubsGrid As RadGridView

        Public Sub New()
            Me.InitializeComponent()

            Dim workbook As Workbook = clubsGrid.ExportToWorkbook()

            ' >> radgridview-export-excel-export-workbook-example_2_double_the_width_of_the_exported_columns-vb
            For i = 0 To workbook.ActiveWorksheet.UsedCellRange.ColumnCount - 1
                workbook.ActiveWorksheet.Columns(i).SetWidth(New ColumnWidth(clubsGrid.Columns(i).ActualWidth * 2, True))
            Next
            ' << radgridview-export-excel-export-workbook-example_2_double_the_width_of_the_exported_columns-vb
        End Sub

        ' >> radgridview-export-excel-export-workbook-example_1_export_radgridview_to_a_workbook_and_modify_cell_style-vb
        Private Sub Button_Click(sender As Object, e As RoutedEventArgs)
            'Instantiate the Workbook object
            Dim workbook As Workbook = clubsGrid.ExportToWorkbook()

            'Modify the created Workbook
            Dim wbStyle = workbook.Styles("Normal")
            wbStyle.ForeColor = New ThemableColor(Colors.Green)
            wbStyle.FontFamily = New ThemableFontFamily(ThemeFontType.Major)
            wbStyle.FontSize = UnitHelper.PointToDip(16)
            wbStyle.VerticalAlignment = RadVerticalAlignment.Top

            'Export the Workbook to an Excel file
            Dim dialog As SaveFileDialog = New SaveFileDialog()
            dialog.DefaultExt = "xlsx"
            dialog.Filter = String.Format("{1} files (\*.{0})|\*.{0}|All files (\*.\*)|\*.\*", "xlsx", "Excel")
            dialog.FilterIndex = 1

            If dialog.ShowDialog() = True Then
                Dim provider = New XlsxFormatProvider()
                Using output = dialog.OpenFile()
                    provider.Export(workbook, output, Nothing)
                End Using
            End If
        End Sub
        ' << radgridview-export-excel-export-workbook-example_1_export_radgridview_to_a_workbook_and_modify_cell_style-vb       
    End Class
End Namespace
