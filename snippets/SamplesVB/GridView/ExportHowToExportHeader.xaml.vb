Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Windows.Controls

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class ExportHowToExportHeader
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radgridview-export-how-to-export-header-example_2_handle_the_elementexporting_event-vb
        Private Sub clubsGrid_ElementExporting(sender As Object, e As GridViewElementExportingEventArgs)
            If e.Value IsNot Nothing AndAlso e.Value.GetType() Is GetType(TextBlock) Then e.Value = TryCast(e.Value, TextBlock).Text
        End Sub
        ' << radgridview-export-how-to-export-header-example_2_handle_the_elementexporting_event-vb
    End Class
End Namespace
