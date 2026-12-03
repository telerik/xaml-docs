Imports System.Windows

Namespace WpfApplication.SamplesCS.ChartView
    Public Partial Class FeaturesRendering
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()

        End Sub
        ' 
        ' <!-- >> radchartview-features-rendering-block_2-xaml -->
        ' <telerik:RadCartesianChart.Series>
        ' <telerik:LineSeries>
        ' 	  <telerik:LineSeries.RenderOptions>
        ' 		  <telerik:Direct2DRenderOptions/>
        ' 	  </telerik:LineSeries.RenderOptions>
        ' </telerik:LineSeries>
        ' </telerik:RadCartesianChart.Series>
        ' <!-- << radchartview-features-rendering-block_2-xaml -->
        ' 
    End Class
End Namespace
