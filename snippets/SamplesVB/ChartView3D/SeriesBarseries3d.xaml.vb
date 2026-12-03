Imports System.Windows
Imports System.Collections.ObjectModel

Namespace WpfApplication.SamplesCS.ChartView3D
    Public Partial Class SeriesBarseries3d
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radchartview3d-series-barseries3d-example_2_defining_a_model_for_the_data_points_and_setting_up_the_data_context-vb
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
        ' << radchartview3d-series-barseries3d-example_2_defining_a_model_for_the_data_points_and_setting_up_the_data_context-vb
    End Class
End Namespace
