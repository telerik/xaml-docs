using System;
using Telerik.Charting;
using System.Windows;
using Telerik.Windows.Controls;
using Telerik.Windows.Controls.ChartView;

namespace WpfApplication.SamplesCS.ChartView
{
    public partial class FeaturesBehaviorsTrackball : Window
    {
        ChartTrackBallBehavior trackballBehavior;
        public FeaturesBehaviorsTrackball()
        {
            this.InitializeComponent();
            // >> radchartview-features-behaviors-trackball-example_7_updating_the_trackball_position-cs
            trackballBehavior.Position = new Point(250, 150);
            // << radchartview-features-behaviors-trackball-example_7_updating_the_trackball_position-cs
        }



        // >> radchartview-features-behaviors-trackball-example_9_canceling_the_trackball_showing_when_the_mouse_is_close_to_a_specific_category-cs
        private void ChartTrackBallBehavior_TrackInfoUpdated(object sender, Telerik.Windows.Controls.ChartView.TrackBallInfoEventArgs e)
        {
            var closestDataPoint = (CategoricalDataPoint)e.Context.ClosestDataPoint.DataPoint;
            if (closestDataPoint.Category.Equals("C"))
            {
                e.Context.DataPointInfos.Clear();
            }
        }
        // << radchartview-features-behaviors-trackball-example_9_canceling_the_trackball_showing_when_the_mouse_is_close_to_a_specific_category-cs
    }
}