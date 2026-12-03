Imports System.Windows
Imports System.Collections.ObjectModel

Namespace WpfApplication.SamplesCS.ChartView
    Public Partial Class SeriesCartesianchartSeriesAreaSeriesRangesplineseries
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radchartview-series-cartesianchart-series-area-series-rangesplineseries-example_2_defining_the_view_model-vb
        Public Class PlotInfo
            Public Property Category As String
            Public Property HighValue As Double
            Public Property LowValue As Double
        End Class

        Private Sub SetDataContext()
            '.......
            DataContext = New ObservableCollection(Of PlotInfo) From {
    New PlotInfo() With {
        .Category = "January",
        .HighValue = 5,
        .LowValue = 0
    }
}
'....
        End Sub
        ' << radchartview-series-cartesianchart-series-area-series-rangesplineseries-example_2_defining_the_view_model-vb
    End Class
End Namespace
