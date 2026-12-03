using Telerik.Windows.Controls;
using Telerik.Windows.Controls.ChartView;
using System.Windows;
using System.Collections.ObjectModel;

namespace WpfApplication.SamplesCS.ChartView3D
{
    public partial class GettingStarted : Window
    {
        public GettingStarted()
        {
            this.InitializeComponent();
            // >> radchartview3d-getting-started-example_5_set_up_the_datacontext_of_the_view-cs
            var source = new ObservableCollection<PlotInfo>()
        {
            new PlotInfo() { XValue = 66, YValue = 48, ZValue = 81 },
            new PlotInfo() { XValue = 94, YValue = 15, ZValue = 67 },
            new PlotInfo() { XValue = 26, YValue = 32, ZValue = 21 },
            new PlotInfo() { XValue = 25, YValue = 72, ZValue = 59 },
            new PlotInfo() { XValue = 15, YValue = 73, ZValue = 24 },
            new PlotInfo() { XValue = 65, YValue = 32, ZValue = 17 },
            new PlotInfo() { XValue = 20, YValue = 44, ZValue = 29 },
            new PlotInfo() { XValue = 31, YValue = 10, ZValue = 43 },
            new PlotInfo() { XValue = 17, YValue = 55, ZValue = 39 },
            new PlotInfo() { XValue = 52, YValue = 40, ZValue = 94 },
            new PlotInfo() { XValue = 98, YValue = 60, ZValue = 68 },
            new PlotInfo() { XValue = 87, YValue = 40, ZValue = 35 },
            new PlotInfo() { XValue = 20, YValue = 27, ZValue = 87 },
            new PlotInfo() { XValue = 88, YValue = 35, ZValue = 87 },
            new PlotInfo() { XValue = 91, YValue = 60, ZValue = 51 },
        };

            this.series.DataContext = source;
            // << radchartview3d-getting-started-example_5_set_up_the_datacontext_of_the_view-cs
        }

        // >> radchartview3d-getting-started-example_4_define_the_data_points_model-cs
        public class PlotInfo
        {
            public double XValue { get; set; }
            public double YValue { get; set; }
            public double ZValue { get; set; }
        }
        // << radchartview3d-getting-started-example_4_define_the_data_points_model-cs


    }
}