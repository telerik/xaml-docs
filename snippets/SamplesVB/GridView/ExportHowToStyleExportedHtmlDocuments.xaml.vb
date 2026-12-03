Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Windows.Media

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class ExportHowToStyleExportedHtmlDocuments
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radgridview-export-how-to-style-exported-html-documents-example_1_set_the_properties_of_the_visualparameters-vb
        Private Sub clubsGrid_ElementExporting_1(sender As Object, e As GridViewElementExportingEventArgs)
            If TypeOf e.VisualParameters Is GridViewHtmlVisualExportParameters Then
                Dim param = TryCast(e.VisualParameters, GridViewHtmlVisualExportParameters)
                param.Background = Colors.Red
                param.FontFamily = New FontFamily("Verdana")
                param.FontSize = 30
                param.FontWeight = FontWeights.Bold
                param.Foreground = Colors.Green
                param.Height = 50
                param.TextAlignment = TextAlignment.Center
                param.VerticalAlignment = VerticalAlignment.Bottom
                param.Width = 500
            End If
        End Sub
        ' << radgridview-export-how-to-style-exported-html-documents-example_1_set_the_properties_of_the_visualparameters-vb
    End Class
End Namespace
