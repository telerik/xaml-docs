Imports Microsoft.Win32
Imports System.IO
Imports System.Windows
Imports Telerik.Windows.Controls

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class ExportExcelExportXlsx
        Inherits Window
        Private gridViewExport As RadGridView

        Public Sub New()
            Me.InitializeComponent()
            Dim stream As Stream = Nothing
            ' >> radgridview-export-excel-export-xlsx-example_2_configuring_exportdefaultstyles_setting-vb
            gridViewExport.ExportToXlsx(stream, New GridViewDocumentExportOptions() With {
.ShowColumnHeaders = True,
.ShowColumnFooters = True,
.ShowGroupFooters = True,
.ExportDefaultStyles = True
})
            ' << radgridview-export-excel-export-xlsx-example_2_configuring_exportdefaultstyles_setting-vb

        End Sub

        ' >> radgridview-export-excel-export-xlsx-example_1_use_of_exporttoxlsx_method-vb
        Private Sub btnExport_Click(sender As Object, e As RoutedEventArgs)
            Dim extension = "xlsx"

            Dim dialog As SaveFileDialog = New SaveFileDialog() With {
    .DefaultExt = extension,
    .Filter = String.Format("{1} files (*.{0})|*.{0}|All files (*.*)|*.*", extension, "Excel"),
    .FilterIndex = 1
}

            If dialog.ShowDialog() = True Then
                Using stream As Stream = dialog.OpenFile()
                    gridViewExport.ExportToXlsx(stream, New GridViewDocumentExportOptions() With {
.ShowColumnFooters = True,
.ShowColumnHeaders = True,
.ShowGroupFooters = True
})
                End Using
            End If
        End Sub
        ' << radgridview-export-excel-export-xlsx-example_1_use_of_exporttoxlsx_method-vb

        Public Sub DummyMethod1()
            Dim dialog = New OpenFileDialog()

            ' >> radgridview-export-excel-export-xlsx-example_3_setting_the_autofitcolumnswidth_property_to_false-vb
            If dialog.ShowDialog() = True Then
                Using stream As Stream = dialog.OpenFile()
                    gridViewExport.ExportToXlsx(stream, New GridViewDocumentExportOptions() With {
.ShowColumnHeaders = True,
.ShowColumnFooters = True,
.ShowGroupFooters = True,
.ExportDefaultStyles = True,
.AutoFitColumnsWidth = False
})
                End Using
            End If
            ' << radgridview-export-excel-export-xlsx-example_3_setting_the_autofitcolumnswidth_property_to_false-vb

            ' >> radgridview-export-excel-export-xlsx-example_4_setting_showgroupheaderrowaggregates-vb
            If dialog.ShowDialog() = True Then
                Using stream As Stream = dialog.OpenFile()
                    gridViewExport.ExportToXlsx(stream, New GridViewDocumentExportOptions() With {
.ShowColumnFooters = True,
.ShowColumnHeaders = True,
.ShowGroupFooters = True,
.ShowGroupHeaderRowAggregates = False
})
                End Using
            End If
            ' << radgridview-export-excel-export-xlsx-example_4_setting_showgroupheaderrowaggregates-vb
        End Sub
    End Class
End Namespace
