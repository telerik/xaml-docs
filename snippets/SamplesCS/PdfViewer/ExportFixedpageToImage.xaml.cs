using System.Windows;
using System.Windows.Media;
using Telerik.Documents.Fixed.Model;
using Telerik.Windows.Controls;
using Telerik.Documents.Fixed.Model;
using Telerik.Windows.Documents.UI;

namespace WpfApplication.SamplesCS.PdfViewer
{
    public partial class ExportFixedpageToImage : Window
    {
        RadFixedPage radFixedPageInstance;
        public ExportFixedpageToImage()
        {
            this.InitializeComponent();
            // >> radpdfviewer-export-fixedpage-to-image-block_1-cs
            ThumbnailFactory thumbnailFactory = new ThumbnailFactory();
            ImageSource imageSource = thumbnailFactory.CreateThumbnail(radFixedPageInstance, new Size(150, 250));
            // << radpdfviewer-export-fixedpage-to-image-block_1-cs
        }



    }
}