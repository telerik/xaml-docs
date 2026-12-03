Imports System.Windows
Imports Telerik.Windows.Controls.ChartView

Namespace WpfApplication.SamplesCS.ChartView
    Public Partial Class AxesMultipleaxes
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radchartview-axes-multipleaxes-block_4-vb
        Private Sub ChartSeriesProvider_SeriesCreated(sender As Object, e As ChartSeriesCreatedEventArgs)
            Dim series = CType(e.Series, CartesianSeries)
            series.VerticalAxis = New LinearAxis() With {
                .Title = "Series Axis"
            }
        End Sub
        ' << radchartview-axes-multipleaxes-block_4-vb
    End Class
End Namespace
