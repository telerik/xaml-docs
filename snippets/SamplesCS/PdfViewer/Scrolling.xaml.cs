using System;
using System.Windows;
using System.Windows.Media;
using Telerik.Documents.Fixed.Model;
using Telerik.Documents.Fixed.Model.Navigation;
using Telerik.Documents.Fixed.Search;
using Telerik.Windows.Controls;

namespace WpfApplication.SamplesCS.PdfViewer
{
    public partial class Scrolling : Window
    {
        RadPdfViewer pdfViewer;
        public Scrolling()
        {
            this.InitializeComponent();
            // >> radpdfviewer-scrolling-block_4-cs

            this.pdfViewer.VerticalScrollBar.Width = 20;
            this.pdfViewer.VerticalScrollBar.MinHeight = 20;
            this.pdfViewer.VerticalScrollBar.MaxHeight = 200;

            this.pdfViewer.HorizontalScrollBar.Height = 30;
            this.pdfViewer.HorizontalScrollBar.MinWidth = 100;
            this.pdfViewer.HorizontalScrollBar.MaxWidth = 400;
            // << radpdfviewer-scrolling-block_4-cs

            // >> radpdfviewer-scrolling-block_1-cs

            this.pdfViewer.ScrollToHorizontalOffset(50);
            // << radpdfviewer-scrolling-block_1-cs

            // >> radpdfviewer-scrolling-block_2-cs

            this.pdfViewer.ScrollToVerticalOffset(50);
            // << radpdfviewer-scrolling-block_2-cs

            // >> radpdfviewer-scrolling-block_3-cs

            string search = "word";
            RadFixedDocument document = this.pdfViewer.Document;

            SearchResult result = this.pdfViewer.Find(search);

            if (result == null || result == SearchResult.NotFound)
            {
                MessageBox.Show("Not Found");
                return;
            }

            document.Selection.Clear();
            document.CaretPosition.MoveToPosition(result.Range.StartPosition);
            this.pdfViewer.Select(result.Range);

            RadFixedPage page = result.Range.StartPosition.Page;
            PathGeometry geometry = document.Selection.GetSelectionGeometry(page);

            double top = double.MaxValue;
            foreach (PathFigure figure in geometry.Figures)
            {
                top = Math.Min(top, figure.StartPoint.Y);

                PolyLineSegment polyline = (System.Windows.Media.PolyLineSegment)figure.Segments[0];
                foreach (Point point in polyline.Points)
                {
                    top = Math.Min(top, point.Y);
                }
            }

            Location location = new Location { Page = page, Top = top, };
            this.pdfViewer.GoToDestination(location);
            // << radpdfviewer-scrolling-block_3-cs
        }





    }
}