using Telerik.Windows.Controls;
using System.Windows;
using System.IO;
using System.Windows.Media;

namespace WpfApplication.SamplesCS.DiagramCodeSnippets
{
    public partial class FeaturesImageExport : Window
    {
        public FeaturesImageExport()
        {
            this.InitializeComponent();
            Stream stream = new FileStream(@"c:\temp\xDiagram.png", FileMode.Create);
            // >> raddiagram-features-image-export-block_7-cs
            xDiagram.ExportToImage(stream, backgroundBrush: new SolidColorBrush(Colors.BlanchedAlmond), margin: new Thickness(20));
            // << raddiagram-features-image-export-block_7-cs

            // >> raddiagram-features-image-export-block_9-cs
            //export to BMP
            xDiagram.Export("bmp");
            //export to PNG
            //xDiagram.Export("png");
            // << raddiagram-features-image-export-block_9-cs

            // >> raddiagram-features-image-export-block_11-cs
            Telerik.Windows.Controls.Diagrams.DiagramCommands.Export.Execute("bmp", null);
            // << raddiagram-features-image-export-block_11-cs
        }

        // >> raddiagram-features-image-export-block_3-cs
        private void ExportToImage(object sender, RoutedEventArgs e)
        {
            using (var stream = File.Open(@"c:\temp\xDiagram.png", FileMode.Create))
            {
                xDiagram.ExportToImage(stream);
            }
        }
        // << raddiagram-features-image-export-block_3-cs

        // >> raddiagram-features-image-export-block_4-cs
        private void ExportToImage2(object sender, RoutedEventArgs e)
        {
            using (var stream = File.Open(@"c:\temp\xDiagram.png", FileMode.Create))
            {
                xDiagram.ExportToImage(stream, null, new Rect(10, 10, 150, 150), new Size(200, 600));
            }
        }
        // << raddiagram-features-image-export-block_4-cs

        // >> raddiagram-features-image-export-block_5-cs
        private void ExportToImage3(object sender, RoutedEventArgs e)
        {
            using (var stream = File.Open(@"c:\temp\xDiagram.png", FileMode.Create))
            {
                xDiagram.ExportToImage(stream, null, new Rect(10, 10, 150, 150));
            }
        }
        // << raddiagram-features-image-export-block_5-cs

        // >> raddiagram-features-image-export-block_6-cs
        private void ExportToImage4(object sender, RoutedEventArgs e)
        {
            using (var stream = File.Open(@"c:\temp\xDiagram.png", FileMode.Create))
            {
                xDiagram.ExportToImage(stream, backgroundBrush: new SolidColorBrush(Colors.BlanchedAlmond));
            }
        }
        // << raddiagram-features-image-export-block_6-cs


    }
}