Imports Telerik.Charting
Imports System.Windows
Imports System.Collections.ObjectModel
Imports Telerik.Windows.Controls.ChartView

Namespace WpfApplication.SamplesCS.ChartView
    Public Partial Class EmptyDataPoints
        Inherits Window
        Private lineSeries As LineSeries
        Private scatterLineSeries As ScatterLineSeries
        Public Sub New()
            Me.InitializeComponent()
            ' >> radchartview-empty-data-points-creating_an_empty_data_point_in_code-vb
            lineSeries.DataPoints.Add(New CategoricalDataPoint() With {
                .Category = "C4",
                .Value = Nothing
            })

            scatterLineSeries.DataPoints.Add(New ScatterDataPoint() With {
                .XValue = 4,
                .YValue = Nothing
            })
            ' << radchartview-empty-data-points-creating_an_empty_data_point_in_code-vb

            ' >> radchartview-empty-data-points-populating_with_data-vb
            Dim dataItems = New ObservableCollection(Of PlotInfo)()
            ' add other data points here
            dataItems.Add(New PlotInfo() With {
                .Category = "Category 4",
                .Value = Nothing
            })
            ' add other data points here
            ' << radchartview-empty-data-points-populating_with_data-vb
        End Sub



        ' >> radchartview-empty-data-points-defining_the_data_point_model-vb
        Public Class PlotInfo
            Public Property Category As String
            Public Property Value As Double?
        End Class
        ' << radchartview-empty-data-points-defining_the_data_point_model-vb


    End Class
End Namespace
