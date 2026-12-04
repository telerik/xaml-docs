using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;
using Telerik.Windows.Controls;
using Telerik.Windows.Controls.Map;

namespace WpfApplication.SamplesCS.Map
{
    public partial class FeaturesInformationLayerExtendedData : Window
    {
        public FeaturesInformationLayerExtendedData()
        {
            this.InitializeComponent();

            void Test1()
            {
                // >> radmap-features-information-layer-extended-data-block_2-cs
                // Create extended property set.
                // It can be shared between the number
                // of the map shapes.
                ExtendedPropertySet propertySet = new ExtendedPropertySet();
                propertySet.RegisterProperty("Name", "City Name", typeof(string), String.Empty);
                propertySet.RegisterProperty("Population", "Population", typeof(int), 0);
                MapEllipse sofiaEllipse = new MapEllipse()
                {
                    ShapeFill = new MapShapeFill()
                    {
                        Stroke = new SolidColorBrush(Colors.Red),
                        StrokeThickness = 2,
                        Fill = new SolidColorBrush(Colors.Transparent)
                    },
                    Width = 20,
                    Height = 20,
                    Location = new Location(42.6957539183824, 23.3327663758679),
                };
                // Create extended data for the ellipse
                // using existing property set.
                ExtendedData sofiaData = new ExtendedData(propertySet);
                // Set the extended properties.
                sofiaData.SetValue("Name", "Sofia");
                sofiaData.SetValue("Population", 1300000);

                // Assign extended data to the map shape.
                sofiaEllipse.ExtendedData = sofiaData;
                this.informationLayer.Items.Add(sofiaEllipse);
                // << radmap-features-information-layer-extended-data-block_2-cs
            }

            void Test2()
            {

                // >> radmap-features-information-layer-extended-data-block_4-cs
                ExtendedPropertySet propertySet = new ExtendedPropertySet();
                propertySet.RegisterProperty("Name", "City Name", typeof(string), String.Empty);
                propertySet.RegisterProperty("Population", "Population", typeof(int), 0);
                MapEllipse sofiaEllipse = new MapEllipse()
                {
                    ShapeFill = new MapShapeFill()
                    {
                        Stroke = new SolidColorBrush(Colors.Red),
                        StrokeThickness = 2,
                        Fill = new SolidColorBrush(Colors.Transparent)
                    },
                    Width = 20,
                    Height = 20,
                    Location = new Location(42.6957539183824, 23.3327663758679),
                };
                ExtendedData sofiaData = new ExtendedData(propertySet);
                sofiaData.SetValue("Name", "Sofia");
                sofiaData.SetValue("Population", 1300000);
                sofiaEllipse.ExtendedData = sofiaData;
                // Assign tooltip which uses the extended properties.
                ToolTip tooltip = new ToolTip();
                Binding tooltipBinding = new Binding()
                {
                    Converter = new ExtendedDataConverter(),
                    ConverterParameter = "{Name}: {Population} people",
                    Source = sofiaEllipse.ExtendedData
                };
                tooltip.SetBinding(ContentProperty, tooltipBinding);
                ToolTipService.SetToolTip(sofiaEllipse, tooltip);
                this.informationLayer.Items.Add(sofiaEllipse);
                // << radmap-features-information-layer-extended-data-block_4-cs
            }
        }



    }
}