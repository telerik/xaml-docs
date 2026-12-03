Imports System
Imports Telerik.Charting
Imports System.Windows
Imports System.Collections.ObjectModel
Imports Telerik.Windows.Controls
Imports Telerik.Windows.Controls.ChartView

Namespace WpfApplication.SamplesCS.ChartView
    Public Partial Class FeaturesLabelsCustomSeriesLabelsStrategy
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub
        Public Class MyCustomLabelStrategy
            Inherits ChartSeriesLabelStrategy
            ' >> radchartview-features-labels-custom-series-labels-strategy-example_1_setting_labelstrategyoptions-vb
            Public Overrides ReadOnly Property Options As LabelStrategyOptions
                Get
                    Return LabelStrategyOptions.Content Or LabelStrategyOptions.Arrange
                End Get
            End Property
            ' << radchartview-features-labels-custom-series-labels-strategy-example_1_setting_labelstrategyoptions-vb
        End Class


        ' >> radchartview-features-labels-custom-series-labels-strategy-example_2_defining_view_models-vb
        Public Class DataItem
            Public Property Category As String
            Public Property Value As Double
        End Class

        Public Class MainViewModel
            Public Property SeriesData As ObservableCollection(Of ObservableCollection(Of DataItem))
            Private r As Random = New Random()
            Public Sub New()
                SeriesData = New ObservableCollection(Of ObservableCollection(Of DataItem))() From {
    GenerateData(10, 50),
    GenerateData(100, 300)
}
            End Sub

            Private Function GenerateData(valueRangeStart As Integer, valueRangeEnd As Integer) As ObservableCollection(Of DataItem)
                Dim result = New ObservableCollection(Of DataItem)()
                Dim startDate = New DateTime(2018, 4, 10)
                For i = 0 To 20
                    result.Add(New DataItem() With {
                        .Category = "Category " & i.ToString(),
                        .Value = r.Next(valueRangeStart, valueRangeEnd)
                    })
                Next
                Return result
            End Function
        End Class
        ' << radchartview-features-labels-custom-series-labels-strategy-example_2_defining_view_models-vb



        ' >> radchartview-features-labels-custom-series-labels-strategy-example_4_setting_datacontext_of_the_window-xaml
        Public Sub SetDataContext()
            DataContext = New MainViewModel()
        End Sub
        ' << radchartview-features-labels-custom-series-labels-strategy-example_4_setting_datacontext_of_the_window-xaml
    End Class


    ' >> radchartview-features-labels-custom-series-labels-strategy-example_5_creating_custom_chartserieslabelstrategy-vb
    Public Class PercentageLabelStrategy
        Inherits ChartSeriesLabelStrategy
        Public Overrides ReadOnly Property Options As LabelStrategyOptions
            Get
                Return LabelStrategyOptions.Content
            End Get
        End Property

        Public Overrides Function GetLabelContent(point As DataPoint, labelIndex As Integer) As Object
            Dim dataPoint = CType(point, CategoricalDataPoint)
            Dim series = CType(point.Presenter, ChartSeries)
            Dim chart = CType(series.Chart, RadCartesianChart)

            Dim sum As Double = 0
            For Each barSeries As BarSeries In chart.Series
                For Each dp In barSeries.DataPoints
                    If Equals(dp.Category, dataPoint.Category) Then
                        sum += dp.Value.Value
                        Exit For
                    End If
                Next
            Next

            Dim finalContent As String = point.Label.ToString()
            Dim categoricalPoint = TryCast(point, CategoricalDataPoint)
            If categoricalPoint IsNot Nothing Then
                Dim percentageResult = categoricalPoint.Value / sum
                finalContent = String.Format("{0:P0}", percentageResult)
            End If
            Return finalContent
        End Function
    End Class
    ' << radchartview-features-labels-custom-series-labels-strategy-example_5_creating_custom_chartserieslabelstrategy-vb
End Namespace
