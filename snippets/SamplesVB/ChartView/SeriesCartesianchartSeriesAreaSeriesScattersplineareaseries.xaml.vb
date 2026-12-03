Imports System.Windows
Imports System.Collections.ObjectModel

Namespace WpfApplication.SamplesCS.ChartView
    Public Partial Class SeriesCartesianchartSeriesAreaSeriesScattersplineareaseries
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radchartview-series-cartesianchart-series-area-series-scattersplineareaseries-example_2_defining_the_view_model-vb
        Public Class PlotInfo
            Public Property XValue As Double
            Public Property YValue As Double
        End Class

        Private Sub SetDataContext()
            '.......
            DataContext = New ObservableCollection(Of PlotInfo) From {
    New PlotInfo() With {
        .XValue = 0,
        .YValue = 2
    }
}
'....
        End Sub
        ' << radchartview-series-cartesianchart-series-area-series-scattersplineareaseries-example_2_defining_the_view_model-vb
    End Class
End Namespace
