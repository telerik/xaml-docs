Imports System
Imports Telerik.Charting
Imports System.Windows
Imports System.Collections.ObjectModel

Namespace WpfApplication.SamplesCS.ChartView
    Public Partial Class SeriesCartesianchartSeriesBubbleSeriesBubbleseries
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radchartview-series-cartesianchart-series-bubble-series-bubbleseries-block_2-vb
        Public Class PlotInfo
            Public Property XCat As String
            Public Property YVal As Integer
            Public Property Size As Double
        End Class

        Private Sub SetDataContext()
            DataContext = New ObservableCollection(Of PlotInfo) From {
    New PlotInfo With {
        .XCat = "France",
        .YVal = 20,
        .Size = 50
    }
}
'....
        End Sub
        ' << radchartview-series-cartesianchart-series-bubble-series-bubbleseries-block_2-vb
    End Class

    ' >> radchartview-series-cartesianchart-series-bubble-series-bubbleseries-block_6-vb
    Public Class CustomBubbleSizeSelector
        Inherits ChartBubbleSizeSelector
        Public Shared Overloads Function SelectBubbleSize(bubbleSize As Double) As Double
            Return Math.Abs(bubbleSize) / 1000
        End Function

        Public Overrides Function SelectBubbleSize(dataPoint As IBubbleDataPoint) As RadSize
            Dim size = SelectBubbleSize(dataPoint.BubbleSize.Value)
            Return New RadSize(size, size)
        End Function
    End Class
    ' << radchartview-series-cartesianchart-series-bubble-series-bubbleseries-block_6-vb
End Namespace
