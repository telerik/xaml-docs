Imports Telerik.Windows.Controls
Imports System.Windows
Imports Telerik.Windows.Controls.GridView

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class ExportHowToStyleExportedExcelmlDocuments
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radgridview-export-how-to-style-exported-excelml-documents-example_1_set_the_style_of_the_exported_element-vb
        Private Sub clubsGrid_ElementExporting(sender As Object, e As GridViewElementExportingEventArgs)
            If e.Element = ExportElement.Cell Then
                Dim column = TryCast(e.Context, GridViewDataColumn)
                If Equals(column.Header.ToString(), "Name") Then
                    TryCast(e.VisualParameters, GridViewExcelMLVisualExportParameters).StyleId = "someStyle"
                End If
            End If
        End Sub
        ' << radgridview-export-how-to-style-exported-excelml-documents-example_1_set_the_style_of_the_exported_element-vb

        ' >> radgridview-export-how-to-style-exported-excelml-documents-example_2_define_a_style-vb
        Private Sub clubsGrid_InitializingExcelMLStyles(sender As Object, e As ExcelMLStylesEventArgs)
            Dim style As ExcelMLStyle = New ExcelMLStyle("someStyle")
            style.Alignment.Horizontal = ExcelMLHorizontalAlignment.Automatic
            style.Font.Size = 15
            style.Font.Italic = True
            e.Styles.Add(style)
        End Sub
        ' << radgridview-export-how-to-style-exported-excelml-documents-example_2_define_a_style-vb
    End Class
End Namespace
