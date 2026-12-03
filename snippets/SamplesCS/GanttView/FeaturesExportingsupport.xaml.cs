using Telerik.Windows.Controls;
using System.Windows;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media.Imaging;
using Telerik.Windows.Controls.GanttView;

namespace WpfApplication.SamplesCS.GanttView
{
    public partial class FeaturesExportingsupport : Window
    {
        public FeaturesExportingsupport()
        {
            this.InitializeComponent();
        }

        // >> radganttview-features-exportingsupport-block_1-cs
        public class GanttPaginator : DocumentPaginator
        {
            private IList<BitmapSource> exportImages;

            public GanttPaginator(IEnumerable<BitmapSource> exportImages)
            {
                this.exportImages = exportImages.ToList();
            }

            public override DocumentPage GetPage(int pageNumber)
            {
                var bitmap = this.exportImages[pageNumber];
                var imageSize = new Size(bitmap.Width, bitmap.Height);
                var image = new Image { Source = bitmap };
                image.Measure(imageSize);
                image.Arrange(new Rect(imageSize));
                image.UpdateLayout();
                return new DocumentPage(image);
            }

            public override bool IsPageCountValid
            {
                get { return true; }
            }

            public override int PageCount
            {
                get { return exportImages.Count(); }
            }

            public override Size PageSize
            {
                get
                {
                    return new Size(796.8, 1123.2);
                }
                set
                {
                    throw new NotImplementedException();
                }
            }

            public override IDocumentPaginatorSource Source
            {
                get { return null; }
            }
        }
        // << radganttview-features-exportingsupport-block_1-cs

        // >> radganttview-features-exportingsupport-block_2-cs
        public static class PrintingService
        {
            public static void Print(RadGanttView ganttView)
            {
                var printDialog = new PrintDialog();
                if (printDialog.ShowDialog() == true)
                {
                    var exportImages = Enumerable.Empty<BitmapSource>();
                    var printingSettings = new ImageExportSettings(new Size(printDialog.PrintableAreaWidth, printDialog.PrintableAreaHeight), true, GanttArea.AllAreas);
                    using (var export = ganttView.ExportingService.BeginExporting(printingSettings))
                    {
                        exportImages = export.ImageInfos.ToList().Select(info => info.Export());
                    }

                    var paginator = new GanttPaginator(exportImages);
                    printDialog.PrintDocument(paginator, "Print demo");
                }
            }
        }
        // << radganttview-features-exportingsupport-block_2-cs

        // >> radganttview-features-exportingsupport-block_4-cs
        private void PrintButtonClick(object sender, RoutedEventArgs e)
        {
            PrintingService.Print(this.GanttView);
        }
        // << radganttview-features-exportingsupport-block_4-cs
    }
}