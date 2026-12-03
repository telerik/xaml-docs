Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.IO
Imports Microsoft.Win32
Imports Telerik.Documents.Model

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class ExportPdfExportPdf
        Inherits Window
        Private gridViewExport As RadGridView = New RadGridView()

        Public Sub New()
            Me.InitializeComponent()

            Dim stream As Stream = Nothing
            Dim dialog = New OpenFileDialog()

            ' >> radgridview-export-pdf-export-pdf-example_2_configuring_exportdefaultstyles_property-vb

            gridViewExport.ExportToPdf(stream, New GridViewPdfExportOptions() With {
.ShowColumnHeaders = True,
.ShowColumnFooters = True,
.ShowGroupFooters = True,
.ExportDefaultStyles = True
})
            ' << radgridview-export-pdf-export-pdf-example_2_configuring_exportdefaultstyles_property-vb

            ' >> radgridview-export-pdf-export-pdf-example_3_setting_the_autofitcolumnswidth_property_to_false-vb

            gridViewExport.ExportToPdf(stream, New GridViewDocumentExportOptions() With {
.ShowColumnHeaders = True,
.ShowColumnFooters = True,
.ShowGroupFooters = True,
.ExportDefaultStyles = True,
.AutoFitColumnsWidth = False
})
            ' << radgridview-export-pdf-export-pdf-example_3_setting_the_autofitcolumnswidth_property_to_false-vb            
        End Sub

        Public Sub DummyMethod1()
            Dim dialog = New OpenFileDialog()

            ' >> radgridview-export-pdf-export-pdf-example_4_setting_showgroupheaderrowaggregates-vb
            If dialog.ShowDialog() = True Then
                Using stream As Stream = dialog.OpenFile()
                    gridViewExport.ExportToPdf(stream, New GridViewDocumentExportOptions() With {
.ShowColumnFooters = True,
.ShowColumnHeaders = True,
.ShowGroupFooters = True,
.ShowGroupHeaderRowAggregates = False
})
                End Using
            End If
            ' << radgridview-export-pdf-export-pdf-example_4_setting_showgroupheaderrowaggregates-vb
        End Sub

        ' >> radgridview-export-pdf-export-pdf-example_1_usage_of_method_exporttopdf-vb
        Private Sub btnExport_Click(sender As Object, e As RoutedEventArgs)
            Dim extension = "pdf"

            Dim dialog As SaveFileDialog = New SaveFileDialog() With {
    .DefaultExt = extension,
    .Filter = String.Format("{1} files (*.{0})|*.{0}|All files (*.*)|*.*", extension, "Pdf"),
    .FilterIndex = 1
}

            If dialog.ShowDialog() = True Then
                Using stream As Stream = dialog.OpenFile()
                    gridViewExport.ExportToPdf(stream, New GridViewPdfExportOptions() With {
.ShowColumnFooters = True,
.ShowColumnHeaders = True,
.ShowGroupFooters = True,
.PageOrientation = PageOrientation.Landscape
})
                End Using
            End If
        End Sub
        ' << radgridview-export-pdf-export-pdf-example_1_usage_of_method_exporttopdf-vb
    End Class
End Namespace
