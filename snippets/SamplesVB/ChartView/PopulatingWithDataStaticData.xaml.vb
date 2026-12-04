Imports System.Windows
Imports System.Windows.Media
Imports Telerik.Charting
Imports Telerik.Windows.Controls
Imports Telerik.Windows.Controls.ChartView

Namespace WpfApplication.SamplesCS.ChartView
    Public Partial Class PopulatingWithDataStaticData
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
            ' >> radchartview-populating-with-data-static-data-example_5_declare_a_chart_in_code_behind-vb
            Dim chart As RadCartesianChart = New RadCartesianChart()
            chart.HorizontalAxis = New CategoricalAxis()
            chart.VerticalAxis = New LinearAxis() With {
                .Maximum = 100
            }
            Dim line As LineSeries = New LineSeries()
            line.Stroke = New SolidColorBrush(Colors.Orange)
            line.StrokeThickness = 2
            line.DataPoints.Add(New CategoricalDataPoint() With {
                .Value = 20
            })
            line.DataPoints.Add(New CategoricalDataPoint() With {
                .Value = 40
            })
            line.DataPoints.Add(New CategoricalDataPoint() With {
                .Value = 35
            })
            line.DataPoints.Add(New CategoricalDataPoint() With {
                .Value = 40
            })
            line.DataPoints.Add(New CategoricalDataPoint() With {
                .Value = 30
            })
            line.DataPoints.Add(New CategoricalDataPoint() With {
                .Value = 50
            })
            chart.Series.Add(line)
            Me.LayoutRoot.Children.Add(chart)
            ' << radchartview-populating-with-data-static-data-example_5_declare_a_chart_in_code_behind-vb
        End Sub


    End Class
End Namespace
