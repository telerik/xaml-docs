using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Resources;
using Telerik.Windows.Controls;
using Telerik.Windows.Controls.Map;

namespace WpfApplication.SamplesCS.Map
{
    public partial class FeaturesInformationLayerShapefilesSupport : Window
    {
        public FeaturesInformationLayerShapefilesSupport()
        {
            this.InitializeComponent();
            // >> radmap-features-information-layer-shapefiles-support-block_2-cs
            this.informationLayer.Reader = new MapShapeReader();
            (this.informationLayer.Reader as MapShapeReader).Source = new Uri("/Silverlight.Help.RadMapSamples;component/Data/world.shp", UriKind.RelativeOrAbsolute);
            (this.informationLayer.Reader as MapShapeReader).DataSource = new Uri("/Silverlight.Help.RadMapSamples;component/Data/world.dbf", UriKind.RelativeOrAbsolute);
            // << radmap-features-information-layer-shapefiles-support-block_2-cs


            // >> radmap-features-information-layer-shapefiles-support-block_3-cs
            StreamResourceInfo shapeResourceInfo = Application.GetResourceStream(new Uri("/Silverlight.Help.RadMapSamples;component/Data/world.shp", UriKind.RelativeOrAbsolute));
            StreamResourceInfo dbfResourceInfo = Application.GetResourceStream(new Uri("/Silverlight.Help.RadMapSamples;component/Data/world.dbf", UriKind.RelativeOrAbsolute));
            List<FrameworkElement> shapes = ShapeFileReader.Read(shapeResourceInfo.Stream, dbfResourceInfo.Stream);
            foreach (var shape in shapes)
            {
                this.informationLayer.Items.Add(shape);
            }
            // << radmap-features-information-layer-shapefiles-support-block_3-cs

        }





    }
}