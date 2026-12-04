using Telerik.Windows.Controls;
using Telerik.Windows.Controls.ChartView;
using System.Windows;
using System;
using System.Collections.ObjectModel;
using System.Windows.Media;
using System.Windows.Media.Media3D;

namespace WpfApplication.SamplesCS.ChartView3D
{
    public partial class SeriesLineseries3d : Window
    {
        public SeriesLineseries3d()
        {
            this.InitializeComponent();
        }

        // >> radchartview3d-series-lineseries3d-example_2_defining_a_model_for_the_data_points_and_setting_up_the_data_context-cs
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
        // << radchartview3d-series-lineseries3d-example_2_defining_a_model_for_the_data_points_and_setting_up_the_data_context-cs

        void SetPointSize()
        {
            LineSeries3D lineSeries = new LineSeries3D();
            // >> radchartview3d-series-lineseries3d-example_5_setting_point_size_in_code-cs
            lineSeries.PointSize = new Size3D(60, 60, 60);
            // << radchartview3d-series-lineseries3d-example_5_setting_point_size_in_code-cs
        }






    }

    // >> radchartview3d-series-lineseries3d-example_9_implementing_a_material_selector-cs
    public class LineMaterialSelector : MaterialSelector
    {
        private static Random randomNumberGenerator = new Random();
        public override Material SelectMaterial(object context)
        {
            Brush brush = GetRandomBrush();
            return new DiffuseMaterial(brush);
        }

        private static Brush GetRandomBrush()
        {
            byte red = (byte)randomNumberGenerator.Next(1, 255);
            byte green = (byte)randomNumberGenerator.Next(1, 255);
            byte blue = (byte)randomNumberGenerator.Next(1, 255);
            return new SolidColorBrush(Color.FromRgb(red, green, blue));
        }
    }
    // << radchartview3d-series-lineseries3d-example_9_implementing_a_material_selector-cs

    // >> radchartview3d-series-lineseries3d-example_11_implementing_a_geometry_selector-cs
    public class LineGeometrySelector : Geometry3DSelector
    {
        public Geometry3D Geometry1 { get; set; }
        public Geometry3D Geometry2 { get; set; }

        int count = 0;
        public override Geometry3D SelectGeometry(object context)
        {
            count++;
            if (count % 2 == 0)
            {
                return this.Geometry1;
            }
            return this.Geometry2;
        }
    }
    // << radchartview3d-series-lineseries3d-example_11_implementing_a_geometry_selector-cs
}