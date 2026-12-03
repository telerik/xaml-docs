Imports System
Imports System.Windows
Imports Telerik.Charting
Imports Telerik.Windows.Controls.ChartView

Namespace WpfApplication.SamplesCS.ChartView
    Public Partial Class AxesAxisRange
        Inherits Window
        Private linearAxis As LinearAxis = New LinearAxis()
        Private dateTimeContinuousAxis As DateTimeContinuousAxis = New DateTimeContinuousAxis()
        Public Sub New()
            Me.InitializeComponent()

            ' >> radchartview-axes-axis-range-setting_axis_range_in_c-vb
            linearAxis.Minimum = 100
            linearAxis.Maximum = 1000

            dateTimeContinuousAxis.Minimum = Date.Today
            dateTimeContinuousAxis.Maximum = Date.Today.AddMonths(12)
            ' << radchartview-axes-axis-range-setting_axis_range_in_c-vb

            ' >> radchartview-axes-axis-range-getting_the_actual_range_of_a_linearaxis-vb
            Dim actualRange = linearAxis.ActualRange
            Dim actualVisibleRange = linearAxis.ActualVisibleRange
            Dim actualMajorStep = linearAxis.ActualMajorStep
            ' << radchartview-axes-axis-range-getting_the_actual_range_of_a_linearaxis-vb
        End Sub



        ' >> radchartview-axes-axis-range-actual_range_and_step_changed_event_handlers-vb
        Private Sub LinearAxis_ActualMajorStepChanged(sender As Object, e As EventArgs)
            Dim axis = CType(sender, LinearAxis)
            Dim majorStep = axis.ActualMajorStep
        End Sub

        Private Sub LinearAxis_ActualVisibleRangeChanged(sender As Object, e As NumericalRangeChangedEventArgs)
            Dim newRange = e.NewRange
            Dim oldRange = e.PreviousRange
        End Sub

        Private Sub LinearAxis_ActualRangeChanged(sender As Object, e As NumericalRangeChangedEventArgs)
            Dim newRange = e.NewRange
            Dim oldRange = e.PreviousRange
        End Sub
        ' << radchartview-axes-axis-range-actual_range_and_step_changed_event_handlers-vb
    End Class
End Namespace
