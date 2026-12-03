Imports System
Imports Telerik.Charting
Imports System.Windows
Imports System.Collections.ObjectModel
Imports Telerik.Windows.Data
Imports Telerik.Windows.Controls.ChartView

Namespace WpfApplication.SamplesCS.ChartView
    Public Partial Class PopulatingWithDataChartdatasource
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()


        End Sub

        ' >> radchartview-populating-with-data-chartdatasource-example_3_creating_the_models-vb
        Public Class SimpleViewModel
            Inherits DependencyObject
            Private r As Random = New Random()
            ''' <summary>
            ''' Identifies the <seecref="Data"/> dependency property.
            ''' </summary>
            Public Shared ReadOnly DataProperty As DependencyProperty = DependencyProperty.Register("Data", GetType(ObservableCollection(Of SalesInfo)), GetType(SimpleViewModel), New PropertyMetadata(Nothing))

            Public Property Data As RadObservableCollection(Of SalesInfo)
                Get
                    Return CType(GetValue(DataProperty), RadObservableCollection(Of SalesInfo))
                End Get
                Set(value As RadObservableCollection(Of SalesInfo))
                    SetValue(DataProperty, value)
                End Set
            End Property

            Public Sub New()
                Dim data = New RadObservableCollection(Of SalesInfo)()

                Dim startDate As Date = New DateTime(2013, 5, 1)

                For i = 0 To 19
                    data.Add(New SalesInfo() With {
                        .Time = startDate.AddDays(i),
                        .Value = i
                    })
                Next

                Me.Data = data
            End Sub
        End Class

        Public Class SalesInfo
            Public Property Time As Date
            Public Property Value As Integer
        End Class
        ' << radchartview-populating-with-data-chartdatasource-example_3_creating_the_models-vb


        Private Sub ChartTrackBallBehavior_TrackInfoUpdated(sender As Object, e As TrackBallInfoEventArgs)
            For Each info In e.Context.DataPointInfos
                Dim dataPoint = info.DataPoint

                ' >> radchartview-populating-with-data-chartdatasource-example_6_getting_data_item_from_the_sampling_result-vb
                Dim samplingInfo = CType(dataPoint.DataItem, DataPointSamplingInfo)
                Dim dataItem = samplingInfo(0)
                ' << radchartview-populating-with-data-chartdatasource-example_6_getting_data_item_from_the_sampling_result-vb
            Next


        End Sub

    End Class
    ' >> radchartview-populating-with-data-chartdatasource-example_5_create_custom_series_and_override_its_aggregate_function-vb
    Public Class MyBarSeries
        Inherits BarSeries
        Protected Overrides Function GetValueAggregateFunction() As ChartAggregateFunction
            Return New ChartMinFunction()
        End Function
    End Class
    ' << radchartview-populating-with-data-chartdatasource-example_5_create_custom_series_and_override_its_aggregate_function-vb



End Namespace
