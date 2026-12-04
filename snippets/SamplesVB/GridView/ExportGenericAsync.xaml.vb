Imports Microsoft.Win32
Imports System.IO
Imports System.Windows
Imports Telerik.Windows.Controls

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class ExportGenericAsync
        Inherits Window
        Private clubsGrid As RadGridView = New RadGridView()

        Public Sub New()
            Me.InitializeComponent()

            ' >> radgridview-export-generic-async-example_1_save_radgridview_s_conteint_in_a_excel_file-vb
            Dim extension = "xls"
            Dim dialog As SaveFileDialog = New SaveFileDialog() With {
    .DefaultExt = extension,
    .Filter = String.Format("{1} files (*.{0})|*.{0}|All files (*.*)|*.*", extension, "Excel"),
    .FilterIndex = 1
}
            If dialog.ShowDialog() = True Then
                Dim stream As Stream = dialog.OpenFile()
                clubsGrid.ExportAsync(stream, New GridViewExportOptions() With {
.Format = ExportFormat.ExcelML,
.ShowColumnHeaders = True,
.ShowColumnFooters = True,
.ShowGroupFooters = False
}, True)
            End If
        End Sub
        ' << radgridview-export-generic-async-example_1_save_radgridview_s_conteint_in_a_excel_file-vb
    End Class
End Namespace
