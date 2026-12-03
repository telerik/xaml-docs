using Telerik.Windows.Controls;
using Telerik.Windows.Controls.ChartView;
using System.Windows;
using System.Windows.Media.Media3D;

namespace WpfApplication.SamplesCS.ChartView3D
{
    public partial class Camera : Window
    {
        RadCartesianChart3D chart;
        public Camera()
        {
            this.InitializeComponent();
            // >> radchartview3d-camera-example_1_getting_setting_the_chart_camera-cs
            // Getting the camera
            System.Windows.Media.Media3D.Camera camera = chart.Camera;

            // Setting the camera
            chart.Camera = new OrthographicCamera();
            // << radchartview3d-camera-example_1_getting_setting_the_chart_camera-cs
        }
    }
}