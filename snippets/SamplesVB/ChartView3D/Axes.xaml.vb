Imports Telerik.Windows.Controls.ChartView
Imports System.Windows
Imports Telerik.Charting

Namespace WpfApplication.SamplesCS.ChartView3D
    Public Partial Class Axes
        Inherits Window
        Private linearAxis3D As LinearAxis3D
        Public Sub New()
            Me.InitializeComponent()
            ' >> radchartview3d-axes-example_15_get_the_actual_range_of_the_axis-vb
            Dim actualRange = linearAxis3D.ActualRange
            ' << radchartview3d-axes-example_15_get_the_actual_range_of_the_axis-vb
        End Sub



        ' >> radchartview3d-axes-example_16_actualrangechanged_event_handler-vb
        Private Sub LinearAxis3D_ActualRangeChanged(sender As Object, e As NumericalRangeChangedEventArgs)
            Dim oldRange = e.PreviousRange
            Dim newRange = e.NewRange
        End Sub
        ' << radchartview3d-axes-example_16_actualrangechanged_event_handler-vb
    End Class
End Namespace
