using Telerik.Windows.Controls;
using Telerik.Windows.Controls.ChartView;
using System.Windows;
using System.Windows.Media.Media3D;

namespace WpfApplication.SamplesCS.ChartView3D
{
    public partial class Lights : Window
    {
        RadCartesianChart3D chart3D;
        public Lights()
        {
            this.InitializeComponent();
            // >> radchartview3d-lights-example_2_adding_lights_in_the_chart_in_code-cs
            chart3D.Lights.Add(new DirectionalLight());
            // << radchartview3d-lights-example_2_adding_lights_in_the_chart_in_code-cs
        }


    }
}