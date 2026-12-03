Imports System.Windows
Imports System.Windows.Controls

' >> radchartview-getting-started-introduction-example_5_required_usings_for_the_chartview_components-vb
Imports Telerik.Charting
Imports Telerik.Windows.Controls
Imports Telerik.Windows.Controls.ChartView
' << radchartview-getting-started-introduction-example_5_required_usings_for_the_chartview_components-vb

Namespace WpfApplication.SamplesCS.ChartView
    Public Partial Class GettingStartedIntroduction
        Inherits Window
        Private LayoutRoot As Grid
        Public Sub New()
            Me.InitializeComponent()
            ' >> radchartview-getting-started-introduction-example_4_sample_chart_definition_in_code-vb
            Dim chart As RadCartesianChart = New RadCartesianChart()
            Dim catAxis As CategoricalAxis = New CategoricalAxis()
            Dim lineAxis As LinearAxis = New LinearAxis()
            chart.HorizontalAxis = catAxis
            chart.VerticalAxis = lineAxis

            Dim barSeries As BarSeries = New BarSeries()
            barSeries.DataPoints.Add(New CategoricalDataPoint() With {
                .Category = "Apples",
                .Value = 20
            })
            barSeries.DataPoints.Add(New CategoricalDataPoint() With {
                .Category = "Bananas",
                .Value = 28
            })
            barSeries.DataPoints.Add(New CategoricalDataPoint() With {
                .Category = "Oranges",
                .Value = 17
            })
            barSeries.DataPoints.Add(New CategoricalDataPoint() With {
                .Category = "Strawberries",
                .Value = 30
            })
            chart.Series.Add(barSeries)

            LayoutRoot.Children.Add(chart)
            ' << radchartview-getting-started-introduction-example_4_sample_chart_definition_in_code-vb
        End Sub
    End Class
End Namespace
