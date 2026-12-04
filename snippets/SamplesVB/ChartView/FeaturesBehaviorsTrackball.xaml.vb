Imports Telerik.Charting
Imports System.Windows
Imports Telerik.Windows.Controls.ChartView

Namespace WpfApplication.SamplesCS.ChartView
    Public Partial Class FeaturesBehaviorsTrackball
        Inherits Window
        Private trackballBehavior As ChartTrackBallBehavior
        Public Sub New()
            Me.InitializeComponent()
            ' >> radchartview-features-behaviors-trackball-example_7_updating_the_trackball_position-vb
            trackballBehavior.Position = New Point(250, 150)
            ' << radchartview-features-behaviors-trackball-example_7_updating_the_trackball_position-vb
        End Sub



        ' >> radchartview-features-behaviors-trackball-example_9_canceling_the_trackball_showing_when_the_mouse_is_close_to_a_specific_category-vb
        Private Sub ChartTrackBallBehavior_TrackInfoUpdated(sender As Object, e As TrackBallInfoEventArgs)
            Dim closestDataPoint = CType(e.Context.ClosestDataPoint.DataPoint, CategoricalDataPoint)
            If closestDataPoint.Category.Equals("C") Then
                e.Context.DataPointInfos.Clear()
            End If
        End Sub
        ' << radchartview-features-behaviors-trackball-example_9_canceling_the_trackball_showing_when_the_mouse_is_close_to_a_specific_category-vb
    End Class
End Namespace
