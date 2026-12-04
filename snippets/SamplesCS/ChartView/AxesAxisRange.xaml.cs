using System;
using System.Windows;
using Telerik.Charting;
using Telerik.Windows.Controls;
using Telerik.Windows.Controls.ChartView;

namespace WpfApplication.SamplesCS.ChartView
{
    public partial class AxesAxisRange : Window
    {
        LinearAxis linearAxis = new LinearAxis();
        DateTimeContinuousAxis dateTimeContinuousAxis = new DateTimeContinuousAxis();
        public AxesAxisRange()
        {
            this.InitializeComponent();

            // >> radchartview-axes-axis-range-setting_axis_range_in_c-cs
            this.linearAxis.Minimum = 100;
            this.linearAxis.Maximum = 1000;

            this.dateTimeContinuousAxis.Minimum = DateTime.Today;
            this.dateTimeContinuousAxis.Maximum = DateTime.Today.AddMonths(12);
            // << radchartview-axes-axis-range-setting_axis_range_in_c-cs

            // >> radchartview-axes-axis-range-getting_the_actual_range_of_a_linearaxis-cs
            ValueRange<double> actualRange = linearAxis.ActualRange;
            ValueRange<double> actualVisibleRange = linearAxis.ActualVisibleRange;
            double actualMajorStep = linearAxis.ActualMajorStep;
            // << radchartview-axes-axis-range-getting_the_actual_range_of_a_linearaxis-cs
        }



        // >> radchartview-axes-axis-range-actual_range_and_step_changed_event_handlers-cs
        private void LinearAxis_ActualMajorStepChanged(object sender, EventArgs e)
        {
            var axis = (LinearAxis)sender;
            double majorStep = axis.ActualMajorStep;
        }

        private void LinearAxis_ActualVisibleRangeChanged(object sender, NumericalRangeChangedEventArgs e)
        {
            ValueRange<double> newRange = e.NewRange;
            ValueRange<double> oldRange = e.PreviousRange;
        }

        private void LinearAxis_ActualRangeChanged(object sender, NumericalRangeChangedEventArgs e)
        {
            ValueRange<double> newRange = e.NewRange;
            ValueRange<double> oldRange = e.PreviousRange;
        }
        // << radchartview-axes-axis-range-actual_range_and_step_changed_event_handlers-cs
    }
}