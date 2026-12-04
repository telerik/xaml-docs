Imports Telerik.Windows.Controls
Imports System.Windows
Imports Telerik.Windows.Controls.GridView.SpreadsheetStreamingExport
Imports Microsoft.Win32

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class ExportExcelExportWithSpreadsheetstreamingexport
        Inherits Window
        Private GridView As RadGridView
        Private dialog As OpenFileDialog

        Public Sub New()
            Me.InitializeComponent()

            ' >> radgridview-export-excel-export-with-spreadsheetstreamingexport-example_1_exporting_radgridview_with_gridviewspreadstreamexport-vb
            Dim spreadStreamExport As GridViewSpreadStreamExport = New GridViewSpreadStreamExport(GridView)
            spreadStreamExport.SheetName = "Sheet1"
            spreadStreamExport.ExportFormat = SpreadStreamExportFormat.Xlsx
            ' << radgridview-export-excel-export-with-spreadsheetstreamingexport-example_1_exporting_radgridview_with_gridviewspreadstreamexport-vb
        End Sub

        Public Sub DummyMethod1()
            ' >> radgridview-export-excel-export-with-spreadsheetstreamingexport-example_1_exporting_radgridview_with_gridviewspreadstreamexport-vb
            Dim spreadStreamExport As GridViewSpreadStreamExport = New GridViewSpreadStreamExport(GridView)
            spreadStreamExport.RunExport(dialog.FileName.ToString(), New SpreadStreamExportRenderer())
            ' << radgridview-export-excel-export-with-spreadsheetstreamingexport-example_1_exporting_radgridview_with_gridviewspreadstreamexport-vb
        End Sub

        Public Sub DummyMethod2()
            ' >> radgridview-export-excel-export-with-spreadsheetstreamingexport-example_2_exporting_radgridview_asynchronously-vb
            Dim spreadStreamExport As GridViewSpreadStreamExport = New GridViewSpreadStreamExport(GridView)
            spreadStreamExport.RunExportAsync(dialog.FileName.ToString(), New SpreadStreamExportRenderer())
            ' << radgridview-export-excel-export-with-spreadsheetstreamingexport-example_2_exporting_radgridview_asynchronously-vb
        End Sub

        Public Sub DummyMethod3()
            ' >> radgridview-export-excel-export-with-spreadsheetstreamingexport-example_3_export_radgridview_with_headers_footers_and_default_styles-vb
            Dim spreadStreamExport As GridViewSpreadStreamExport = New GridViewSpreadStreamExport(GridView)
            spreadStreamExport.RunExport(dialog.FileName.ToString(), New SpreadStreamExportRenderer(), New GridViewSpreadStreamExportOptions() With {
.ShowColumnHeaders = True,
.ShowColumnFooters = True,
.ExportDefaultStyles = True
})
            ' << radgridview-export-excel-export-with-spreadsheetstreamingexport-example_3_export_radgridview_with_headers_footers_and_default_styles-vb
        End Sub
    End Class
End Namespace
