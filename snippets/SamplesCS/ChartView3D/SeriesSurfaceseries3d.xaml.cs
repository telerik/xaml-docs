using Telerik.Windows.Controls;
using Telerik.Windows.Controls.ChartView;
using System.Windows;
using System.Collections.ObjectModel;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using System.Windows.Controls;

namespace WpfApplication.SamplesCS.ChartView3D
{
    public partial class SeriesSurfaceseries3d : Window
    {
        public SeriesSurfaceseries3d()
        {
            this.InitializeComponent();
        }

        // >> radchartview3d-series-surfaceseries3d-example_7_defining_the_view_model_of_the_data_points-cs
        public class PlotInfo
        {
            public string XValue { get; set; }
            public string YValue { get; set; }
            public double ZValue { get; set; }
            public Color Color { get; set; }
        }
        // << radchartview3d-series-surfaceseries3d-example_7_defining_the_view_model_of_the_data_points-cs



        void SetSurfaceDataContext()
        {
            // >> radchartview3d-series-surfaceseries3d-example_8_setting_up_the_datacontext-cs
            var source = new ObservableCollection<PlotInfo>()
            {
                new PlotInfo() { XValue = "1", YValue = "1", ZValue = 9, Color = (Color)ColorConverter.ConvertFromString("#C02E1D") },
                new PlotInfo() { XValue = "2", YValue = "1", ZValue = 7, Color = (Color)ColorConverter.ConvertFromString("#D94E1F") },
                new PlotInfo() { XValue = "3", YValue = "1", ZValue = 6, Color = (Color)ColorConverter.ConvertFromString("#F16C20") },
                new PlotInfo() { XValue = "4", YValue = "1", ZValue = 5, Color = (Color)ColorConverter.ConvertFromString("#EF8B2C") },
                new PlotInfo() { XValue = "5", YValue = "1", ZValue = 6.5, Color = (Color)ColorConverter.ConvertFromString("#ECAA38") },
                new PlotInfo() { XValue = "6", YValue = "1", ZValue = 6, Color = (Color)ColorConverter.ConvertFromString("#FDB813") },
                new PlotInfo() { XValue = "7", YValue = "1", ZValue = 5, Color = (Color)ColorConverter.ConvertFromString("#EBC844") },
                new PlotInfo() { XValue = "8", YValue = "1", ZValue = 4, Color = (Color)ColorConverter.ConvertFromString("#EEF66C") },
                new PlotInfo() { XValue = "1", YValue = "2", ZValue = 9, Color = (Color)ColorConverter.ConvertFromString("#0D3C55") },
                new PlotInfo() { XValue = "2", YValue = "2", ZValue = 7, Color = (Color)ColorConverter.ConvertFromString("#0F5B78") },
                new PlotInfo() { XValue = "3", YValue = "2", ZValue = 6, Color = (Color)ColorConverter.ConvertFromString("#117899") },
                new PlotInfo() { XValue = "4", YValue = "2", ZValue = 5, Color = (Color)ColorConverter.ConvertFromString("#1395BA") },
                new PlotInfo() { XValue = "5", YValue = "2", ZValue = 6.5, Color = (Color)ColorConverter.ConvertFromString("#5CA793") },
                new PlotInfo() { XValue = "6", YValue = "2", ZValue = 6, Color = (Color)ColorConverter.ConvertFromString("#54A421") },
                new PlotInfo() { XValue = "7", YValue = "2", ZValue = 5, Color = (Color)ColorConverter.ConvertFromString("#A2B86C") },
                new PlotInfo() { XValue = "8", YValue = "2", ZValue = 4, Color = (Color)ColorConverter.ConvertFromString("#98DA6B") },
            };

            this.surfaceSeries.DataContext = source;
            // << radchartview3d-series-surfaceseries3d-example_8_setting_up_the_datacontext-cs
        }



        // >> radchartview3d-series-surfaceseries3d-example_11_setting_display_direction-cs
        private void SetTriangleIndices()
        {
            surfaceSeries.TriangleIndices = GetTriangleIndices();
        }
        private Int32Collection GetTriangleIndices()
        {
            //get the triangle indices
            return new Int32Collection();
        }
        // << radchartview3d-series-surfaceseries3d-example_11_setting_display_direction-cs




        void SetSurfacePointSize()
        {
            // >> radchartview3d-series-surfaceseries3d-example_13_setting_point_size_in_code-cs
            surfaceSeries.PointSize = new Size3D(60, 60, 60);
            // << radchartview3d-series-surfaceseries3d-example_13_setting_point_size_in_code-cs
        }
    }




    class WrapperClass : UserControl
    {
        // >> radchartview3d-series-surfaceseries3d-example_2_defining_a_model_for_the_data_points_and_setting_up_the_data_context-cs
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
        // << radchartview3d-series-surfaceseries3d-example_2_defining_a_model_for_the_data_points_and_setting_up_the_data_context-cs
    }
}