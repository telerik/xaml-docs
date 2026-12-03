Imports Telerik.Charting
Imports System.Windows
Imports Telerik.Windows.Controls.ChartView

Namespace WpfApplication.SamplesCS.ChartView
    Public Partial Class Events
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radchartview-events-example_1_panoffsetchanged_event_arguments-vb
        Private Sub RadCartesianChart_PanOffsetChanged(sender As Object, e As ChartPanOffsetChangedEventArgs)
            Dim previousPanOffset = e.PreviousPanOffset
            Dim newPanOffset = e.NewPanOffset
        End Sub
        ' << radchartview-events-example_1_panoffsetchanged_event_arguments-vb

        ' >> radchartview-events-example_2_zoomchanged_event_arguments-vb
        Private Sub RadCartesianChart_ZoomChanged(sender As Object, e As ChartZoomChangedEventArgs)
            Dim previousZoom = e.PreviousZoom
            Dim newZoom = e.NewZoom
        End Sub
        ' << radchartview-events-example_2_zoomchanged_event_arguments-vb

        ' >> radchartview-events-example_3_actualrangechanged_event_arguments-vb
        Private Sub DateTimeContinuousAxis_ActualRangeChanged(sender As Object, e As DateTimeRangeChangedEventArgs)
            Dim previousRange = e.PreviousRange
            Dim newRange = e.NewRange
        End Sub
        ' << radchartview-events-example_3_actualrangechanged_event_arguments-vb

        ' >> radchartview-events-example_4_actualvisiblerangechanged_event_arguments-vb
        Private Sub DateTimeContinuousAxis_ActualVisibleRangeChanged(sender As Object, e As DateTimeRangeChangedEventArgs)
            Dim previousRange = e.PreviousRange
            Dim newRange = e.NewRange
        End Sub
        ' << radchartview-events-example_4_actualvisiblerangechanged_event_arguments-vb

        ' >> radchartview-events-example_5_positionchanged_event_arguments-vb
        Private Sub ChartCrosshairBehavior_PositionChanged(sender As Object, e As ChartCrosshairPositionChangedEventArgs)
            Dim data = e.Data
            Dim newPosition = e.Position
        End Sub
        ' << radchartview-events-example_5_positionchanged_event_arguments-vb

        ' >> radchartview-events-example_6_positionchanging_event_arguments-vb
        Private Sub ChartTrackBallBehavior_PositionChanging(sender As Object, e As TrackBallPositionChangingEventArgs)
            Dim previousPosition = e.PreviousPosition
            Dim newPosition = e.NewPosition
        End Sub
        ' << radchartview-events-example_6_positionchanging_event_arguments-vb

        ' >> radchartview-events-example_6_trackinfoupdated_event_arguments-vb
        Private Sub ChartTrackBallBehavior_TrackInfoUpdated(sender As Object, e As TrackBallInfoEventArgs)
            Dim context = e.Context
            Dim test = e.Header
        End Sub
        ' << radchartview-events-example_6_trackinfoupdated_event_arguments-vb

        ' >> radchartview-events-example_7_selectionchanged_event_arguments-vb
        Private Sub ChartSelectionBehavior_SelectionChanged(sender As Object, e As ChartSelectionChangedEventArgs)
            Dim selectedPoints = e.AddedPoints
            Dim unSelectedPoints = e.RemovedPoints
        End Sub
        ' << radchartview-events-example_7_selectionchanged_event_arguments-vb

        ' >> radchartview-events-example_8_seriescreated_event_arguments-vb
        Private Sub ChartSeriesProvider_SeriesCreated(sender As Object, e As ChartSeriesCreatedEventArgs)
            Dim test = e.Context
            Dim createdSeries = e.Series
        End Sub
        ' << radchartview-events-example_8_seriescreated_event_arguments-vb

        ' >> radchartview-events-example_9_annotationcreated_event_arguments-vb
        Private Sub ChartAnnotationsProvider_AnnotationCreated(sender As Object, e As ChartAnnotationCreatedEventArgs)
            Dim test = e.Context
            Dim createdAnnotation = e.Annotation
        End Sub
        ' << radchartview-events-example_9_annotationcreated_event_arguments-vb
    End Class
End Namespace
