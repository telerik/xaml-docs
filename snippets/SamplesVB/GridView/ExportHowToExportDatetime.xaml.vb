Imports Telerik.Windows.Controls
Imports System.Windows
Imports Telerik.Windows.Controls.GridView
Imports Telerik.Documents.Spreadsheet.Model
Imports Telerik.Windows.Controls.GridView.SpreadsheetStreamingExport
Imports Telerik.Documents.SpreadsheetStreaming

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class ExportHowToExportDatetime
        Inherits Window
        Private radGridView As RadGridView

        Public Sub New()
            Me.InitializeComponent()

            ' >> radgridview-export-how-to-export-datetime-exporting_datetime_values_to_excel-vb
            AddHandler radGridView.ElementExportingToDocument, Sub(s, e)
                                                                   If e.Element = ExportElement.Cell Then
                                                                       Dim cellExportingArgs = TryCast(e, GridViewCellExportingEventArgs)
                                                                       If TryCast(cellExportingArgs.Column, GridViewDataColumn) Is radGridView.Columns(1) Then
                                                                           Dim parameters = TryCast(cellExportingArgs.VisualParameters, GridViewDocumentVisualExportParameters)
                                                                           parameters.Style = New CellSelectionStyle() With {
                                                       .Format = New CellValueFormat("m/d/yyyy")
                                                   }
                                                                       End If
                                                                   End If
                                                               End Sub
            ' << radgridview-export-how-to-export-datetime-exporting_datetime_values_to_excel-vb

        End Sub

        ' >> radgridview-export-how-to-export-datetime-specify_a_format_when_exporting_with_the_gridviewspreadstreamexport_class-vb
        Private Shared Sub SpreadStreamExport_ElementExportingToDocument(sender As Object, e As GridViewSpreadStreamElementExportingEventArgs)
            If e.Element = SpreadStreamExportElement.Cell AndAlso TypeOf e.Value Is Date Then
                e.Style = New SpreadStreamCellStyle() With {
                        .CellFormat = New SpreadCellFormat() With {
        .NumberFormat = BuiltInNumberFormats.GetDayMonthLongYear() & " " & BuiltInNumberFormats.GetHourMinuteSecondAMPM()
    }
}
            End If
        End Sub
        ' << radgridview-export-how-to-export-datetime-specify_a_format_when_exporting_with_the_gridviewspreadstreamexport_class-vb
    End Class
End Namespace
