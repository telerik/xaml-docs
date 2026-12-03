Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class ExportHowToColumnOfCell
        Inherits Window
        Private gridViewExport As RadGridView = New RadGridView()

        Public Sub New()
            Me.InitializeComponent()

            Dim cellStyle = New Telerik.Windows.Controls.GridView.CellSelectionStyle()

            ' >> radgridview-export-how-to-column-of-cell-example_3_getting_the_column_of_the_corresponding_cell-vb
            AddHandler gridViewExport.ElementExportingToDocument, Sub(s, e)
                                                                      If e.Element = ExportElement.Cell Then
                                                                          Dim cellExportingArgs = TryCast(e, GridViewCellExportingEventArgs)
                                                                          If cellExportingArgs.Column Is gridViewExport.Columns(2) Then
                                                                              TryCast(cellExportingArgs.VisualParameters, GridViewDocumentVisualExportParameters).Style = cellStyle
                                                                          End If
                                                                      End If
                                                                  End Sub
            ' << radgridview-export-how-to-column-of-cell-example_3_getting_the_column_of_the_corresponding_cell-vb
        End Sub

    End Class
End Namespace
