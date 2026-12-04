Imports Telerik.Windows.Controls
Imports System.Windows
Imports Telerik.Windows.Data
Imports System

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class ExportHowToExportGroupHeaderCellContent
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radgridview-export-how-to-export-group-header-cell-content-example_1_custom_group_header_cell_export_content-vb
        Private Sub Grid_ElementExportingToDocument(sender As Object, e As GridViewElementExportingToDocumentEventArgs)
            If e.Element = ExportElement.GroupHeaderCell Then
                Dim group = TryCast(e.DataContext, QueryableCollectionViewGroup)
                Dim value As String = group.Key.ToString() & " (" & group.ItemCount.ToString() & " items)" & New [String](" "c, 4)
                For Each result In group.AggregateResults
                    value += result.Caption & " " & result.FormattedValue.ToString() & New [String](" "c, 4)
                Next

                e.Value = value
            End If
        End Sub
        ' << radgridview-export-how-to-export-group-header-cell-content-example_1_custom_group_header_cell_export_content-vb
    End Class
End Namespace
