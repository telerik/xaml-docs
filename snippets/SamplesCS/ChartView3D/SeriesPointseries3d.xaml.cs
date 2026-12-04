using Telerik.Windows.Controls;
using Telerik.Windows.Controls.ChartView;
using System.Windows;
using System.Collections.ObjectModel;
using System.Windows.Media.Media3D;

namespace WpfApplication.SamplesCS.ChartView3D
{
    public partial class SeriesPointseries3d : Window
    {
        public SeriesPointseries3d()
        {
            this.InitializeComponent();
        }

        // >> radchartview3d-series-pointseries3d-example_2_defining_a_model_for_the_data_points_and_setting_up_the_data_context-cs
        public class PlotInfo
        {
            public double XValue { get; set; }
            public double YValue { get; set; }
            public double ZValue { get; set; }
        }

        void SetDataContext()
        {
            //.......
            this.DataContext = new ObservableCollection<PlotInfo>
            {
                new PlotInfo { XValue = 10, YValue = 20, ZValue = 150, },
            	//....
            };
        }
        // << radchartview3d-series-pointseries3d-example_2_defining_a_model_for_the_data_points_and_setting_up_the_data_context-cs

        void SetPointSize()
        {
            PointSeries3D pointSeries = new PointSeries3D();
            // >> radchartview3d-series-pointseries3d-example_5_setting_point_size_in_code-cs
            pointSeries.PointSize = new Size3D(60, 60, 60);
            // << radchartview3d-series-pointseries3d-example_5_setting_point_size_in_code-cs
        }
    }
}