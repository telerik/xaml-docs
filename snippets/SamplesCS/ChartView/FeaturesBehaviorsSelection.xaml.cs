using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Windows;
using Telerik.Charting;
using Telerik.Windows.Controls;
using Telerik.Windows.Controls.ChartView;

namespace WpfApplication.SamplesCS.ChartView
{
    public partial class FeaturesBehaviorsSelection : Window
    {
        public FeaturesBehaviorsSelection()
        {
            this.InitializeComponent();

            // >> radchartview-features-behaviors-selection-example_10_getting_the_selected_data_points-cs
            ReadOnlyDataPointCollection currentSelection = this.radCartesianChart.SelectedPoints;
            // << radchartview-features-behaviors-selection-example_10_getting_the_selected_data_points-cs

            // >> radchartview-features-behaviors-selection-example_11_selecting_a_data_point_from_a_pointseries-cs
            var chartSeries = (PointSeries)this.radCartesianChart.Series[0];
            CategoricalDataPoint dataPoint = chartSeries.DataPoints[0];
            dataPoint.IsSelected = true;
            // << radchartview-features-behaviors-selection-example_11_selecting_a_data_point_from_a_pointseries-cs
        }

        private void ChartSelectionBehavior_SelectionChanged(object sender, ChartSelectionChangedEventArgs e)
        {

        }
    }
    class WrapperClass2
    {

        // >> radchartview-features-behaviors-selection-example_1_define_the_data_point_model-cs
        public class PlotInfo
        {
            public string Category { get; set; }
            public double Value { get; set; }
        }
        // << radchartview-features-behaviors-selection-example_1_define_the_data_point_model-cs
        class MyUserControl : System.Windows.Controls.UserControl
        {
            // >> radchartview-features-behaviors-selection-example_2_populating_with_data-cs
            private static Random r = new Random();
            public MyUserControl()
            {
                var source = new ObservableCollection<PlotInfo>();
                for (int i = 0; i < 10; i++)
                {
                    source.Add(new PlotInfo() { Category = "C" + i, Value = r.Next(100, 300) });
                }
                this.DataContext = source;
            }
            // << radchartview-features-behaviors-selection-example_2_populating_with_data-cs

            // >> radchartview-features-behaviors-selection-example_9_selectionchanged_event_handler-cs
            private void ChartSelectionBehavior_SelectionChanged(object sender, Telerik.Windows.Controls.ChartView.ChartSelectionChangedEventArgs e)
            {
                IList<DataPoint> selectedPoints = e.AddedPoints;
                IList<DataPoint> deselectedPoints = e.RemovedPoints;
            }
            // << radchartview-features-behaviors-selection-example_9_selectionchanged_event_handler-cs
        }
    }
}