Imports System.Collections.ObjectModel
Imports System.Windows
Imports Telerik.Windows.Controls.ChartView
Imports WpfApplication.SamplesCS.ChartView.SeriesCartesianchartSeriesBarSeriesScatterrangebarseries

Namespace WpfApplication.SamplesCS.ChartView
    Public Partial Class SeriesCartesianchartSeriesBarSeriesScatterrangebarseries
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radchartview-series-cartesianchart-series-bar-series-scatterrangebarseries-defining_the_data_item_model-vb
        Public Class ScatterBarInfo
            Public Property HorizontalLow As Double
            Public Property HorizontalHigh As Double
            Public Property VerticalLow As Double
            Public Property VerticalHigh As Double

            Public Sub New(horizontalLow As Double, horizontalHigh As Double, verticalLow As Double, verticalHigh As Double)
                Me.HorizontalLow = horizontalLow
                Me.HorizontalHigh = horizontalHigh
                Me.VerticalLow = verticalLow
                Me.VerticalHigh = verticalHigh
            End Sub
        End Class
        ' << radchartview-series-cartesianchart-series-bar-series-scatterrangebarseries-defining_the_data_item_model-vb


    End Class
    Friend Class MyUserControl
        Private scatterRangeBarSeries As ScatterRangeBarSeries

        ' >> radchartview-series-cartesianchart-series-bar-series-scatterrangebarseries-populating_with_data-vb
        Public Sub New()
            Dim source = New ObservableCollection(Of ScatterBarInfo)()
            source.Add(New ScatterBarInfo(0, 4, 8, 10))
            source.Add(New ScatterBarInfo(6, 10, 1, 6))
            source.Add(New ScatterBarInfo(1, 1.5, 1, 6.5))
            source.Add(New ScatterBarInfo(3, 3.5, 4, 5))
            source.Add(New ScatterBarInfo(8, 11, 7, 11))
            scatterRangeBarSeries.ItemsSource = source
        End Sub
        ' << radchartview-series-cartesianchart-series-bar-series-scatterrangebarseries-populating_with_data-vb
    End Class
End Namespace
