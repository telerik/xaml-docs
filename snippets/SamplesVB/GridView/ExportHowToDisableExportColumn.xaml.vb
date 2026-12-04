Imports System.IO
Imports System.Windows
Imports Telerik.Windows.Controls

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class ExportHowToDisableExportColumn
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
            Dim stream As Stream = Nothing
            Dim gridView = New RadGridView()

            ' >> radgridview-export-how-to-disable-export-column-example_4_disabling_the_export_of_a_particular_column-vb
            Dim opt = New GridViewDocumentExportOptions() With {
    .ShowColumnHeaders = True
}
            opt.ExcludedColumns.Add(gridView.Columns(0))

            gridView.ExportToPdf(stream, opt)
            ' << radgridview-export-how-to-disable-export-column-example_4_disabling_the_export_of_a_particular_column-vb
        End Sub


    End Class
End Namespace
