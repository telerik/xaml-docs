Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class ExportHowToExportPagedData
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radgridview-export-how-to-export-paged-data-example_1_handling_the_elementexporting_event-vb
        Private Sub clubsGrid_ElementExporting(sender As Object, e As GridViewElementExportingEventArgs)
            If e.Element = ExportElement.Cell Then
                Dim column = TryCast(e.Context, GridViewDataColumn)
                If Equals(column.Header.ToString(), "My String Column") Then
                    e.Value = String.Format("=T(""{0}"")", e.Value)
                End If
            End If
        End Sub
        ' << radgridview-export-how-to-export-paged-data-example_1_handling_the_elementexporting_event-vb
    End Class
End Namespace
