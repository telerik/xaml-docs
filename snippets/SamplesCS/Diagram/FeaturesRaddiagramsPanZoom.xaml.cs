using System.Windows;
using System.Collections.Generic;
using System.Linq;
using Telerik.Windows.Controls;
using Telerik.Windows.Controls.Diagrams;
using Telerik.Windows.Diagrams.Core;

namespace WpfApplication.SamplesCS.DiagramCodeSnippets
{
    public partial class FeaturesRaddiagramsPanZoom : Window
    {
        public FeaturesRaddiagramsPanZoom()
        {
            this.InitializeComponent();
            // >> raddiagram-features-raddiagrams-pan-zoom-block_2-cs
            DiagramConstants.MinimumZoom = 0.2;
            DiagramConstants.MaximumZoom = 10;
            // << raddiagram-features-raddiagrams-pan-zoom-block_2-cs
        }



        // >> raddiagram-features-raddiagrams-pan-zoom-block_3-cs
        //zoom in with a factor of 0.67
        private void CustomZoomIn()
        {
            this.xDiagram.ZoomIn(0.67);
        }
        //zoom out with a factor of 0.67
        private void CustomZoomOut()
        {
            this.xDiagram.ZoomOut(0.67);
        }
        // << raddiagram-features-raddiagrams-pan-zoom-block_3-cs

        // >> raddiagram-features-raddiagrams-pan-zoom-block_4-cs
        //zoom in around the point with coordinates of (125,200)
        private void ZoomIn(object sender, RoutedEventArgs e)
        {
            this.xDiagram.ZoomIn(null, new Point(125, 200));
        }
        //zoom out around the point with coordinates of (100,125)
        private void ZoomOut(object sender, RoutedEventArgs e)
        {
            this.xDiagram.ZoomOut(null, new Point(100, 125));
        }
        // << raddiagram-features-raddiagrams-pan-zoom-block_4-cs

        // >> raddiagram-features-raddiagrams-pan-zoom-block_5-cs
        //zoom in around the point with coordinates of (125,200) with a zoom factor of 0.67
        private void ZoomIn2(object sender, RoutedEventArgs e)
        {
            this.xDiagram.ZoomIn(0.67, new Point(125, 200));
        }
        //zoom out around the point with coordinates of (100,125) with a zoom factor of 0.67
        private void ZoomOut2(object sender, RoutedEventArgs e)
        {
            this.xDiagram.ZoomOut(0.67, new Point(100, 125));
        }
        // << raddiagram-features-raddiagrams-pan-zoom-block_5-cs

        // >> raddiagram-features-raddiagrams-pan-zoom-block_8-cs
        private void xDiagram_PreviewZoom(object sender, DiagramZoomEventArgs e)
        {
            double delta = e.TargetZoom - e.Zoom;
            var newZoom = delta > 0 ? e.Zoom * 1.5 : e.Zoom / 1.5;

            if (DiagramConstants.MinimumZoom <= newZoom && newZoom <= DiagramConstants.MaximumZoom)
            {
                e.TargetZoom = newZoom;
            }
            else
            {
                e.Handled = true;
            }
        }
        // << raddiagram-features-raddiagrams-pan-zoom-block_8-cs

        // >> raddiagram-features-raddiagrams-pan-zoom-block_10-cs
        private List<double> availableZooms = new List<double>() { .1, .125, .16, .2, .25, .33, .5, .67, 1, 1.5, 2, 3, 4, 5, 6, 8, 10 };
        private void xDiagram_PreviewZoom2(object sender, DiagramZoomEventArgs e)
        {
            double delta = e.TargetZoom - e.Zoom;
            int index = this.availableZooms.IndexOf(e.Zoom);
            var newIndex = delta > 0 ? index + 1 : index - 1;

            if (delta != 0 && 0 <= newIndex && newIndex < this.availableZooms.Count)
            {
                e.TargetZoom = this.availableZooms.ElementAt(newIndex);
            }
            else
            {
                e.Handled = true;
            }
        }
        // << raddiagram-features-raddiagrams-pan-zoom-block_10-cs
    }
}