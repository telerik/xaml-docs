Imports Telerik.Windows.Controls
Imports System.Windows
Imports Telerik.Documents.Spreadsheet.Model
Imports Telerik.Windows.Controls.GridView

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class ExportHowToExportNumberFormatstring
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radgridview-export-how-to-export-number-formatstring-example_1_handling_the_elementexportingtodocument_event-vb
        Private Sub Grid_ElementExportingToDocument(sender As Object, e As GridViewElementExportingToDocumentEventArgs)


            Dim d As Double = Nothing, i As Integer = Nothing
            If e.Element = ExportElement.Cell Then
                Dim cellExportingArgs = TryCast(e, GridViewCellExportingEventArgs)
                If cellExportingArgs?.Value Is Nothing Then Return
                Dim tryDouble = Double.TryParse(cellExportingArgs.Value.ToString(), d)
                If tryDouble Then
                    Dim parameters = TryCast(cellExportingArgs.VisualParameters, GridViewDocumentVisualExportParameters)
                    parameters.Style = New CellSelectionStyle() With {
    .Format = New CellValueFormat("0.00")
}
                    cellExportingArgs.Value = d
                    Return
                End If

                Dim tryInt = Integer.TryParse(cellExportingArgs.Value.ToString(), i)
                If tryInt Then
                    Dim parameters = TryCast(cellExportingArgs.VisualParameters, GridViewDocumentVisualExportParameters)
                    parameters.Style = New CellSelectionStyle() With {
    .Format = New CellValueFormat("0")
}
                    cellExportingArgs.Value = i
                    Return
                End If
            End If
        End Sub
        ' << radgridview-export-how-to-export-number-formatstring-example_1_handling_the_elementexportingtodocument_event-vb

        ' >> radgridview-export-how-to-export-number-formatstring-example_2_handling_the_elementexporting_event-vb
        Private Sub Grid_ElementExporting(sender As Object, e As GridViewElementExportingEventArgs)

            Dim i As Integer = Nothing, d As Double = Nothing
            If e.Element = ExportElement.Cell Then
                Dim tryInt = Integer.TryParse(e.Value.ToString().Replace(",", ""), i)
                If tryInt Then
                    e.Value = i
                End If

                Dim tryDouble = Double.TryParse(e.Value.ToString().Replace(",", ""), d)
                If tryDouble Then
                    e.Value = d
                End If
            End If
        End Sub
        ' << radgridview-export-how-to-export-number-formatstring-example_2_handling_the_elementexporting_event-vb
    End Class
End Namespace
