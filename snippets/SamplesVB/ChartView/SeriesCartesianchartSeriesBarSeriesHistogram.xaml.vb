Imports System
Imports System.Windows
Imports System.Collections.ObjectModel
Imports Telerik.Windows.Controls
Imports Telerik.Windows.Controls.ChartView

Namespace WpfApplication.SamplesCS.ChartView
    Public Partial Class SeriesCartesianchartSeriesBarSeriesHistogram
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub
    End Class

    Friend Class WrapperMyUserControl
        Friend Class MyUserControl
            Private histogramSource As ChartHistogramSource
            ' >> radchartview-series-cartesianchart-series-bar-series-histogram-preparing_a_collection_of_numbers-vb
            Public Sub New()
                Dim r = New Random(0)
                Dim source = New ObservableCollection(Of Double)()
                For i = 0 To 49
                    source.Add(r.Next(1, 25))
                Next
                histogramSource.ItemsSource = source
            End Sub
            ' << radchartview-series-cartesianchart-series-bar-series-histogram-preparing_a_collection_of_numbers-vb
        End Class
    End Class


    ' >> radchartview-series-cartesianchart-series-bar-series-histogram-creating_the_data_model-vb
    Public Class HistogramPlotInfo
        Public Property Interval As Double
        Public Property Value As Double
    End Class
    ' << radchartview-series-cartesianchart-series-bar-series-histogram-creating_the_data_model-vb
    Friend Class MyUserControl2
        Private histogramSource As ChartHistogramSource
        ' >> radchartview-series-cartesianchart-series-bar-series-histogram-preparing_a_collection_of_custom_objects-vb
        Public Sub New()

            Dim r = New Random(123456789)
            Dim source = New ObservableCollection(Of HistogramPlotInfo)()
            For i = 5 To 24
                Dim itemsCount As Double = r.Next(1, 15)
                For k As Integer = 0 To itemsCount - 1
                    source.Add(New HistogramPlotInfo() With {
                        .Interval = i,
                        .Value = r.Next(10, 100)
                    })
                Next
            Next
            histogramSource.ItemsSource = source
        End Sub
        ' << radchartview-series-cartesianchart-series-bar-series-histogram-preparing_a_collection_of_custom_objects-vb
    End Class

    ' >> radchartview-series-cartesianchart-series-bar-series-histogram-replacing_the_aggregate_function-vb
    Public Class CustomChartHistogramSource
        Inherits ChartHistogramSource
        Protected Overrides Function GetValueAggregateFunction() As ChartAggregateFunction
            Return New ChartCountFunction()
        End Function
    End Class
    ' << radchartview-series-cartesianchart-series-bar-series-histogram-replacing_the_aggregate_function-vb
End Namespace
