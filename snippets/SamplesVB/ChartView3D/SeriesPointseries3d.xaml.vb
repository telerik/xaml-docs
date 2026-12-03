Imports Telerik.Windows.Controls.ChartView
Imports System.Windows
Imports System.Collections.ObjectModel
Imports System.Windows.Media.Media3D

Namespace WpfApplication.SamplesCS.ChartView3D
    Public Partial Class SeriesPointseries3d
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radchartview3d-series-pointseries3d-example_2_defining_a_model_for_the_data_points_and_setting_up_the_data_context-vb
        Public Class PlotInfo
            Public Property XValue As Double
            Public Property YValue As Double
            Public Property ZValue As Double
        End Class

        Private Sub SetDataContext()
            '.......
            DataContext = New ObservableCollection(Of PlotInfo) From {
    New PlotInfo With {
        .XValue = 10,
        .YValue = 20,
        .ZValue = 150
    }
}
'....
        End Sub
        ' << radchartview3d-series-pointseries3d-example_2_defining_a_model_for_the_data_points_and_setting_up_the_data_context-vb

        Private Sub SetPointSize()
            Dim pointSeries As PointSeries3D = New PointSeries3D()
            ' >> radchartview3d-series-pointseries3d-example_5_setting_point_size_in_code-vb
            pointSeries.PointSize = New Size3D(60, 60, 60)
            ' << radchartview3d-series-pointseries3d-example_5_setting_point_size_in_code-vb
        End Sub
    End Class
End Namespace
