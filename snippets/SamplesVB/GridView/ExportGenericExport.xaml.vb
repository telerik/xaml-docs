Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.IO
Imports Microsoft.Win32

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class ExportGenericExport
        Inherits Window
        Private gridView As RadGridView

        Public Sub New()
            Me.InitializeComponent()

            ' >> radgridview-export-generic-export-example_2_save_content_to_string-vb
            Dim htmlExport = gridView.ToHtml(True)
            ' << radgridview-export-generic-export-example_2_save_content_to_string-vb
        End Sub

        ' >> radgridview-export-generic-export-example_1_save_radgridview_s_content_in_excel_file-vb
        Private Sub btnExport_Click(sender As Object, e As RoutedEventArgs)
            Dim extension = "xls"
            Dim dialog As SaveFileDialog = New SaveFileDialog() With {
    .DefaultExt = extension,
    .Filter = String.Format("{1} files (\*.{0})|\*.{0}|All files (*.*)|*.*", extension, "Excel"),
    .FilterIndex = 1
}
            If dialog.ShowDialog() = True Then
                Using stream As Stream = dialog.OpenFile()
                    gridView.Export(stream, New GridViewExportOptions() With {
.Format = ExportFormat.Html,
.ShowColumnHeaders = True,
.ShowColumnFooters = True,
.ShowGroupFooters = False
})
                End Using
            End If
        End Sub
        ' << radgridview-export-generic-export-example_1_save_radgridview_s_content_in_excel_file-vb
    End Class
End Namespace
