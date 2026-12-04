Imports System.Windows
Imports System.Collections.ObjectModel

Namespace WpfApplication.SamplesCS.ChartView
    Public Partial Class SeriesCartesianchartSeriesAreaSeriesSplineareaseries
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radchartview-series-cartesianchart-series-area-series-splineareaseries-example_2_defining_the_view_model-vb
        Public Class PlotInfo
            Public Property Category As String
            Public Property Value As Double
        End Class

        Private Sub SetDataContext()
            '.......
            DataContext = New ObservableCollection(Of PlotInfo) From {
    New PlotInfo() With {
        .Category = "January",
        .Value = 2
    }
}
'....
        End Sub
        ' << radchartview-series-cartesianchart-series-area-series-splineareaseries-example_2_defining_the_view_model-vb
    End Class
End Namespace
