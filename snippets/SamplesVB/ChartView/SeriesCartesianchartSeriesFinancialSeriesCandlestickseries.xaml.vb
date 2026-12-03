Imports System.Windows
Imports System.Collections.ObjectModel

Namespace WpfApplication.SamplesCS.ChartView
    Public Partial Class SeriesCartesianchartSeriesFinancialSeriesCandlestickseries
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radchartview-series-cartesianchart-series-financial-series-candlestickseries-example_2_defining_the_view_model-vb
        Public Class PlotInfo
            Public Property Category As String
            Public Property Open As Double
            Public Property Close As Double
            Public Property Low As Double
            Public Property High As Double
        End Class

        Private Sub SetDataContext()
            DataContext = New ObservableCollection(Of PlotInfo) From {
    New PlotInfo() With {
        .Category = "January",
        .Open = 5,
        .Close = 4,
        .Low = 2,
        .High = 10
    }
}
'....
        End Sub
        ' << radchartview-series-cartesianchart-series-financial-series-candlestickseries-example_2_defining_the_view_model-vb
    End Class
End Namespace
