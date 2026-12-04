using Telerik.Windows.Controls;
using Telerik.Windows.Controls.ChartView;
using System.Windows;
using Telerik.Charting;

namespace WpfApplication.SamplesCS.ChartView3D
{
    public partial class Axes : Window
    {
        LinearAxis3D linearAxis3D;
        public Axes()
        {
            this.InitializeComponent();
            // >> radchartview3d-axes-example_15_get_the_actual_range_of_the_axis-cs
            ValueRange<double> actualRange = this.linearAxis3D.ActualRange;
            // << radchartview3d-axes-example_15_get_the_actual_range_of_the_axis-cs
        }



        // >> radchartview3d-axes-example_16_actualrangechanged_event_handler-cs
        private void LinearAxis3D_ActualRangeChanged(object sender, Telerik.Charting.NumericalRangeChangedEventArgs e)
        {
            ValueRange<double> oldRange = e.PreviousRange;
            ValueRange<double> newRange = e.NewRange;
        }
        // << radchartview3d-axes-example_16_actualrangechanged_event_handler-cs
    }
}