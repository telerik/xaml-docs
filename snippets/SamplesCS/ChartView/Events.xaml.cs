using System;
using Telerik.Charting;
using System.Windows;
using Telerik.Windows.Controls;
using Telerik.Windows.Controls.ChartView;

namespace WpfApplication.SamplesCS.ChartView
{
    public partial class Events : Window
    {
        public Events()
        {
            this.InitializeComponent();
        }

        // >> radchartview-events-example_1_panoffsetchanged_event_arguments-cs
        private void RadCartesianChart_PanOffsetChanged(object sender, ChartPanOffsetChangedEventArgs e)
        {
            Point previousPanOffset = e.PreviousPanOffset;
            Point newPanOffset = e.NewPanOffset;
        }
        // << radchartview-events-example_1_panoffsetchanged_event_arguments-cs

        // >> radchartview-events-example_2_zoomchanged_event_arguments-cs
        private void RadCartesianChart_ZoomChanged(object sender, ChartZoomChangedEventArgs e)
        {
            Size previousZoom = e.PreviousZoom;
            Size newZoom = e.NewZoom;
        }
        // << radchartview-events-example_2_zoomchanged_event_arguments-cs

        // >> radchartview-events-example_3_actualrangechanged_event_arguments-cs
        private void DateTimeContinuousAxis_ActualRangeChanged(object sender, Telerik.Charting.DateTimeRangeChangedEventArgs e)
        {
            Telerik.Charting.ValueRange<System.DateTime> previousRange = e.PreviousRange;
            Telerik.Charting.ValueRange<System.DateTime> newRange = e.NewRange;
        }
        // << radchartview-events-example_3_actualrangechanged_event_arguments-cs

        // >> radchartview-events-example_4_actualvisiblerangechanged_event_arguments-cs
        private void DateTimeContinuousAxis_ActualVisibleRangeChanged(object sender, Telerik.Charting.DateTimeRangeChangedEventArgs e)
        {
            Telerik.Charting.ValueRange<System.DateTime> previousRange = e.PreviousRange;
            Telerik.Charting.ValueRange<System.DateTime> newRange = e.NewRange;
        }
        // << radchartview-events-example_4_actualvisiblerangechanged_event_arguments-cs

        // >> radchartview-events-example_5_positionchanged_event_arguments-cs
        private void ChartCrosshairBehavior_PositionChanged(object sender, ChartCrosshairPositionChangedEventArgs e)
        {
            Telerik.Charting.DataTuple data = e.Data;
            Point newPosition = e.Position;
        }
        // << radchartview-events-example_5_positionchanged_event_arguments-cs

        // >> radchartview-events-example_6_positionchanging_event_arguments-cs
        private void ChartTrackBallBehavior_PositionChanging(object sender, TrackBallPositionChangingEventArgs e)
        {
            var previousPosition = e.PreviousPosition;
            var newPosition = e.NewPosition;
        }
        // << radchartview-events-example_6_positionchanging_event_arguments-cs

        // >> radchartview-events-example_6_trackinfoupdated_event_arguments-cs
        private void ChartTrackBallBehavior_TrackInfoUpdated(object sender, TrackBallInfoEventArgs e)
        {
            ChartDataContext context = e.Context;
            object test = e.Header;
        }
        // << radchartview-events-example_6_trackinfoupdated_event_arguments-cs

        // >> radchartview-events-example_7_selectionchanged_event_arguments-cs
        private void ChartSelectionBehavior_SelectionChanged(object sender, ChartSelectionChangedEventArgs e)
        {
            var selectedPoints = e.AddedPoints;
            var unSelectedPoints = e.RemovedPoints;
        }
        // << radchartview-events-example_7_selectionchanged_event_arguments-cs

        // >> radchartview-events-example_8_seriescreated_event_arguments-cs
        private void ChartSeriesProvider_SeriesCreated(object sender, ChartSeriesCreatedEventArgs e)
        {
            object test = e.Context;
            ChartSeries createdSeries = e.Series;
        }
        // << radchartview-events-example_8_seriescreated_event_arguments-cs

        // >> radchartview-events-example_9_annotationcreated_event_arguments-cs
        private void ChartAnnotationsProvider_AnnotationCreated(object sender, ChartAnnotationCreatedEventArgs e)
        {
            object test = e.Context;
            ChartAnnotation createdAnnotation = e.Annotation;
        }
        // << radchartview-events-example_9_annotationcreated_event_arguments-cs
    }
}