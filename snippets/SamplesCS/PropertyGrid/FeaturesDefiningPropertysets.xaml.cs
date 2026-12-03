using Telerik.Windows.Controls;
using System.Windows;
using System.Windows.Media;
using System.Collections.Generic;
using System.Windows.Data;
using System;

namespace WpfApplication.SamplesCS.PropertyGrid
{
    public partial class FeaturesDefiningPropertysets : Window
    {
        RadPropertyGrid RadPropertyGrid;
        public FeaturesDefiningPropertysets()
        {
            this.InitializeComponent();

            // >> radpropertygrid-features-defining-propertysets-block_3-cs
            this.RadPropertyGrid.PropertySet["FillColor"] = Colors.Blue;
            // << radpropertygrid-features-defining-propertysets-block_3-cs

            // >> radpropertygrid-features-defining-propertysets-block_4-cs
            this.RadPropertyGrid.UpdatePropertySetValue("FillColor", Colors.Blue, false);
            // << radpropertygrid-features-defining-propertysets-block_4-cs
        }




        // >> radpropertygrid-features-defining-propertysets-block_6-cs
        private void RadPropertyGrid_AutoGeneratingPropertyDefinition(object sender, Telerik.Windows.Controls.Data.PropertyGrid.AutoGeneratingPropertyDefinitionEventArgs e)
        {
            if (e.PropertyDefinition.DisplayName == "CornersCount")
            {
                e.PropertyDefinition.EditorTemplate = LayoutRoot.Resources["editorTemplate"] as DataTemplate;
            }
        }
        // << radpropertygrid-features-defining-propertysets-block_6-cs



    }
    // >> radpropertygrid-features-defining-propertysets-block_7-cs
    public class MyConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            return Int32.Parse(value.ToString());
        }
        public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            return value;
        }
    }
    // << radpropertygrid-features-defining-propertysets-block_7-cs
    // >> radpropertygrid-features-defining-propertysets-block_1-cs
    public class Ellipse
    {
        public Color FillColor { get; set; }
        public double RadiusX1 { get; set; }
        public double RadiusX2 { get; set; }
        public Point Center { get; set; }
    }

    public class RegularPolygon
    {
        public int CornersCount { get; set; }
        public Color FillColor { get; set; }
        public Point Center { get; set; }
        public double SideLength { get; set; }
    }

    public class ViewModel
    {
        public IEnumerable<object> Shapes
        {
            get
            {
                return new List<object>()
                {
                    new Ellipse()
                    {
                        Center = new Point(1,1),
                        FillColor = Colors.Red,
                        RadiusX1 = 4, RadiusX2 = 2
                        },
                        new RegularPolygon()
                    {
                        Center = new Point(3,2),
                        FillColor = Colors.Blue,
                        CornersCount = 3,
                        SideLength = 10
                    }
                };
            }
        }
    }
    // << radpropertygrid-features-defining-propertysets-block_1-cs
}