using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Resources;
using Telerik.Windows.Controls;
using Telerik.Windows.Controls.Map;

namespace WpfApplication.SamplesCS.Map
{
    public partial class FeaturesInformationLayerKmlDataImport : Window
    {
        public FeaturesInformationLayerKmlDataImport()
        {
            this.InitializeComponent();
            // >> radmap-features-information-layer-kml-data-import-block_2-cs
            this.informationLayer.Reader = new MapShapeReader();
            (this.informationLayer.Reader as MapShapeReader).Source = new Uri("/MyApp;component/Data/bulgaria.kml", UriKind.RelativeOrAbsolute);
            // << radmap-features-information-layer-kml-data-import-block_2-cs
        }



        // >> radmap-features-information-layer-kml-data-import-block_4-cs
        private void LoadKMLData()
        {
            StreamResourceInfo streamResource = Application.GetResourceStream(new Uri("/MyApp;component/Data/bulgaria.kml", UriKind.RelativeOrAbsolute));
            List<FrameworkElement> elements = KmlReader.Read(streamResource.Stream);
            foreach (FrameworkElement element in elements)
            {
                this.informationLayer.Items.Add(element);
            }
        }
        // << radmap-features-information-layer-kml-data-import-block_4-cs

    }
}