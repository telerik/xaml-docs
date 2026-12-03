Imports System.Windows
Imports System.Collections.ObjectModel

Namespace WpfApplication.SamplesCS.ChartView
    Public Partial Class SeriesPiechartSeriesDoughnutseries
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radchartview-series-piechart-series-doughnutseries-example_2_defining_the_view_model-vb
        Public Class PlotInfo
            Public Property Value As Double
        End Class

        Private Sub SetDataContext()
            '.......
            DataContext = New ObservableCollection(Of PlotInfo) From {
    New PlotInfo() With {
        .Value = 43.46
    }
}
'....
        End Sub
        ' << radchartview-series-piechart-series-doughnutseries-example_2_defining_the_view_model-vb
    End Class
End Namespace
