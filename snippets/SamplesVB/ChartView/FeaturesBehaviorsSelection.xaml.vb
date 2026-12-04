Imports System
Imports System.Collections.ObjectModel
Imports System.Windows
Imports Telerik.Windows.Controls.ChartView

Namespace WpfApplication.SamplesCS.ChartView
    Public Partial Class FeaturesBehaviorsSelection
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()

            ' >> radchartview-features-behaviors-selection-example_10_getting_the_selected_data_points-vb
            Dim currentSelection As ReadOnlyDataPointCollection = Me.radCartesianChart.SelectedPoints
            ' << radchartview-features-behaviors-selection-example_10_getting_the_selected_data_points-vb

            ' >> radchartview-features-behaviors-selection-example_11_selecting_a_data_point_from_a_pointseries-vb
            Dim chartSeries = CType(Me.radCartesianChart.Series(0), PointSeries)
            Dim dataPoint = chartSeries.DataPoints(0)
            dataPoint.IsSelected = True
            ' << radchartview-features-behaviors-selection-example_11_selecting_a_data_point_from_a_pointseries-vb
        End Sub

        Private Sub ChartSelectionBehavior_SelectionChanged(sender As Object, e As ChartSelectionChangedEventArgs)

        End Sub
    End Class
    Friend Class WrapperClass2

        ' >> radchartview-features-behaviors-selection-example_1_define_the_data_point_model-vb
        Public Class PlotInfo
            Public Property Category As String
            Public Property Value As Double
        End Class
        ' << radchartview-features-behaviors-selection-example_1_define_the_data_point_model-vb
        Friend Class MyUserControl
            Inherits Controls.UserControl
            ' >> radchartview-features-behaviors-selection-example_2_populating_with_data-vb
            Private Shared r As Random = New Random()
            Public Sub New()
                Dim source = New ObservableCollection(Of PlotInfo)()
                For i = 0 To 9
                    source.Add(New PlotInfo() With {
                        .Category = "C" & i.ToString(),
                        .Value = r.Next(100, 300)
                    })
                Next
                DataContext = source
            End Sub
            ' << radchartview-features-behaviors-selection-example_2_populating_with_data-vb

            ' >> radchartview-features-behaviors-selection-example_9_selectionchanged_event_handler-vb
            Private Sub ChartSelectionBehavior_SelectionChanged(sender As Object, e As ChartSelectionChangedEventArgs)
                Dim selectedPoints = e.AddedPoints
                Dim deselectedPoints = e.RemovedPoints
            End Sub
            ' << radchartview-features-behaviors-selection-example_9_selectionchanged_event_handler-vb
        End Class
    End Class
End Namespace
