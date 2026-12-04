using Telerik.Windows.Controls;
using System.Windows;
using System.Collections.Generic;

namespace WpfApplication.SamplesCS.HeatMap
{
    public partial class Labels : Window
    {
        public Labels()
        {
            this.InitializeComponent();
        }

        public partial class MainWindow
        {
            private FrameworkElement heatMap = new FrameworkElement();
            private void InitializeComponent() { }
        }

        // >> radheatmap-labels-block_1-cs
        public class PlotInfo
        {
            public string Row { get; set; }

            public string Column { get; set; }

            public double Value { get; set; }
        }
        // << radheatmap-labels-block_1-cs

        // >> radheatmap-labels-block_2-cs
        public partial class MainWindow : Window
        {
            public MainWindow()
            {
                this.InitializeComponent();

                var data = new List<PlotInfo>();

                for (int r = 0; r <= 20; r++)
                {
                    for (int c = 0; c <= 20; c++)
                    {
                        var pi = new PlotInfo
                        {
                            Row = string.Format("Row {0}", r),
                            Column = string.Format("Col {0}", c),
                            Value = r + c
                        };
                        data.Add(pi);
                    }
                }

                this.heatMap.DataContext = data;
            }
        }
        // << radheatmap-labels-block_2-cs
    }
}