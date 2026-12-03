using System.IO;
using System.Windows;
using System.Windows.Media.Imaging;
using Telerik.Charting;
using Telerik.Windows.Controls;

namespace WpfApplication.SamplesCS.Map
{
    public partial class FeaturesExportSupport : Window
    {
        RadMap radMap;
        public FeaturesExportSupport()
        {
            this.InitializeComponent();
            // >> radmap-features-export-support-block_1-cs
            radMap.ExportToImage("../../map-image.png");
            // << radmap-features-export-support-block_1-cs

            // >> radmap-features-export-support-block_2-cs
            using (var stream = File.Create("../../map-image.png"))
            {
                radMap.ExportToImage(stream);
            }
            // << radmap-features-export-support-block_2-cs

            // >> radmap-features-export-support-block_3-cs
            radMap.ExportToImage("../../map-image.png", includeMapObjects: true);
            // << radmap-features-export-support-block_3-cs

            // >> radmap-features-export-support-block_4-cs
            radMap.ExportToImage("../../map-image.png", encoder: new PngBitmapEncoder());
            // << radmap-features-export-support-block_4-cs
        }



    }
}