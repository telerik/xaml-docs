using Telerik.Windows.Controls;
using System.Windows;
using System.Windows.Media;
using Telerik.Windows.Controls.Map;

namespace WpfApplication.SamplesCS.Map
{
    public partial class FeaturesVisualizationLayerGraphColorizer : Window
    {
        public FeaturesVisualizationLayerGraphColorizer()
        {
            this.InitializeComponent();


            // >> radmap-features-visualization-layer-graph-colorizer-block_2-cs
            GraphColoriser colorizer = new GraphColoriser();
            colorizer.ShapeFillCollection.Add(new MapShapeFill()
            {
                Fill = new SolidColorBrush(Colors.Green),
                Stroke = new SolidColorBrush(Color.FromArgb(0xFF, 0xB1, 0x94, 0x6D)),
                StrokeThickness = 1
            });
            colorizer.ShapeFillCollection.Add(new MapShapeFill()
            {
                Fill = new SolidColorBrush(Colors.Blue),
                Stroke = new SolidColorBrush(Color.FromArgb(0xFF, 0xB1, 0x94, 0x6D)),
                StrokeThickness = 1
            });
            colorizer.ShapeFillCollection.Add(new MapShapeFill()
            {
                Fill = new SolidColorBrush(Colors.Yellow),
                Stroke = new SolidColorBrush(Color.FromArgb(0xFF, 0xB1, 0x94, 0x6D)),
                StrokeThickness = 1
            });
            colorizer.ShapeFillCollection.Add(new MapShapeFill()
            {
                Fill = new SolidColorBrush(Colors.Orange),
                Stroke = new SolidColorBrush(Color.FromArgb(0xFF, 0xB1, 0x94, 0x6D)),
                StrokeThickness = 1
            });
            colorizer.ShapeFillCollection.Add(new MapShapeFill()
            {
                Fill = new SolidColorBrush(Colors.Aqua),
                Stroke = new SolidColorBrush(Color.FromArgb(0xFF, 0xB1, 0x94, 0x6D)),
                StrokeThickness = 1
            });

            colorizer.HighlightFillCollection.Add(new MapShapeFill()
            {
                Fill = new SolidColorBrush(Colors.Red),
                Stroke = new SolidColorBrush(Color.FromArgb(0xFF, 0xB1, 0x94, 0x6D)),
                StrokeThickness = 1
            });

            this.visualizationLayer.Colorizer = colorizer;
            // << radmap-features-visualization-layer-graph-colorizer-block_2-cs
        }
    }
}