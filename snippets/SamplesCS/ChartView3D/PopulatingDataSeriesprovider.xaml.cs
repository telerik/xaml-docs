using Telerik.Windows.Controls;
using Telerik.Windows.Controls.ChartView;
using System.Windows;
using System;
using System.Globalization;
using System.Windows.Media.Media3D;
using System.Windows.Media;
using System.Collections.ObjectModel;
using System.Windows.Data;

namespace WpfApplication.SamplesCS.ChartView3D
{
    public partial class PopulatingDataSeriesprovider : Window
    {
        public PopulatingDataSeriesprovider()
        {
            this.InitializeComponent();
        }

        // >> radchartview3d-populating-data-seriesprovider-block_3-cs
        public class SeriesViewModel3D
        {
            public Type SeriesType { get; set; } // this can be typeof(PointSeries3D), typeof(BarSeries3D), etc.).
                                                 //other properties here
        }
        // << radchartview3d-populating-data-seriesprovider-block_3-cs

        class WrapperClass
        {
            // >> radchartview3d-populating-data-seriesprovider-block_5-cs
            public class SeriesViewModel3D
            {
                public string SeriesType { get; set; } // this can contain any value, but for this example, lets say you have values like "Bar", "Point", etc.
                                                       //other properties here
            }
            // << radchartview3d-populating-data-seriesprovider-block_5-cs
        }





        // >> radchartview3d-populating-data-seriesprovider-block_11-cs
        private void ChartSeriesProvider3D_SeriesCreated(object sender, Telerik.Windows.Controls.ChartView.ChartSeries3DCreatedEventArgs e)
        {
            if (e.Series is PointSeries3D)
            {
                PointSeries3D pointSeries = ((PointSeries3D)e.Series);
                pointSeries.DefaultVisualMaterial = new DiffuseMaterial(Brushes.Purple);
            }
        }
        // << radchartview3d-populating-data-seriesprovider-block_11-cs
        class WrapperClass3D
        {
            // >> radchartview3d-populating-data-seriesprovider-block_13-cs
            public class PlotInfo3D
            {
                public object X { get; set; }
                public object Y { get; set; }
                public double Z { get; set; }
            }

            public class SeriesViewModel3D
            {
                public string SeriesType { get; set; }

                public ObservableCollection<PlotInfo3D> Items { get; set; }
            }

            public class MainViewModel
            {
                public ObservableCollection<SeriesViewModel3D> Data { get; set; }

                public MainViewModel()
                {
                    this.Data = new ObservableCollection<SeriesViewModel3D>()
                   {
                       new SeriesViewModel3D()
                       {
                           SeriesType  = "Bar",
                           Items = new ObservableCollection<PlotInfo3D>()
                           {
                               new PlotInfo3D() { X = "A", Y = 2020, Z = 5},
                               new PlotInfo3D() { X = "B", Y = 2020, Z = 7},
                               new PlotInfo3D() { X = "C", Y = 2020, Z = 6},
                               new PlotInfo3D() { X = "D", Y = 2020, Z = 8},
                               new PlotInfo3D() { X = "E", Y = 2020, Z = 4}
                           }
                       },
                       new SeriesViewModel3D()
                       {
                           SeriesType = "Bar",
                           Items = new ObservableCollection<PlotInfo3D>()
                           {
                               new PlotInfo3D() { X = "A", Y = 2021, Z = 15},
                               new PlotInfo3D() { X = "B", Y = 2021, Z = 18},
                               new PlotInfo3D() { X = "C", Y = 2021, Z = 19},
                               new PlotInfo3D() { X = "D", Y = 2021, Z = 23},
                               new PlotInfo3D() { X = "E", Y = 2021, Z = 17}
                           }
                       },
                       new SeriesViewModel3D()
                       {
                           SeriesType = "Point",
                           Items = new ObservableCollection<PlotInfo3D>()
                           {
                               new PlotInfo3D() { X = "A", Y = 2022, Z = 21},
                               new PlotInfo3D() { X = "B", Y = 2022, Z = 25},
                               new PlotInfo3D() { X = "C", Y = 2022, Z = 26},
                               new PlotInfo3D() { X = "D", Y = 2022, Z = 25},
                               new PlotInfo3D() { X = "E", Y = 2022, Z = 21}
                           }
                       }
                   };
                }
            }
            // << radchartview3d-populating-data-seriesprovider-block_13-cs
        }
    }
    // >> radchartview3d-populating-data-seriesprovider-block_7-cs
    public class SeriesTypeConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            string seriesType = (string)value;
            if (seriesType == "Point")
            {
                return typeof(PointSeries3D);
            }
            else
            {
                return typeof(BarSeries3D);
            }
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
    // << radchartview3d-populating-data-seriesprovider-block_7-cs
}