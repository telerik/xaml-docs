using Telerik.Windows.Controls;
using Telerik.Windows.Controls.ChartView;
using System.Windows;
using System.Collections.ObjectModel;

namespace WpfApplication.SamplesCS.ChartView3D
{
    public partial class SeriesBarseries3d : Window
    {
        public SeriesBarseries3d()
        {
            this.InitializeComponent();
        }

        // >> radchartview3d-series-barseries3d-example_2_defining_a_model_for_the_data_points_and_setting_up_the_data_context-cs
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
        // << radchartview3d-series-barseries3d-example_2_defining_a_model_for_the_data_points_and_setting_up_the_data_context-cs
    }
}