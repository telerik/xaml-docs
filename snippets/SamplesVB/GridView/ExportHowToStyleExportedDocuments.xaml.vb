Imports Telerik.Windows.Controls
Imports System.Windows
Imports Telerik.Documents.Common.Model
Imports Telerik.Documents.Spreadsheet.Model
Imports Telerik.Windows.Controls.GridView
Imports System.Windows.Media

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class ExportHowToStyleExportedDocuments
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radgridview-export-how-to-style-exported-documents-example_1_style_exported_xlsx_pdf_document-vb
        Private Sub ElementExportingToDocument(sender As Object, e As GridViewElementExportingToDocumentEventArgs)
            If e.Element = ExportElement.HeaderRow Then
                TryCast(e.VisualParameters, GridViewDocumentVisualExportParameters).Style = New CellSelectionStyle() With {
    .FontSize = 20,
    .IsBold = True,
    .Fill = New PatternFill(PatternType.Solid, Colors.Blue, Colors.Blue),
    .ForeColor = New ThemableColor(Colors.White)
}
            ElseIf e.Element = ExportElement.Row Then
                TryCast(e.VisualParameters, GridViewDocumentVisualExportParameters).Style = New CellSelectionStyle() With {
    .Fill = New PatternFill(PatternType.Solid, Colors.White, Colors.White),
    .ForeColor = New ThemableColor(Colors.Black)
}
            End If
        End Sub
        ' << radgridview-export-how-to-style-exported-documents-example_1_style_exported_xlsx_pdf_document-vb
    End Class
End Namespace
