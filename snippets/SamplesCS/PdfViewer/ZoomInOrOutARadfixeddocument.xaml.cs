using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.PdfViewer
{
    public partial class ZoomInOrOutARadfixeddocument : Window
    {
        RadPdfViewer pdfViewer;
        public ZoomInOrOutARadfixeddocument()
        {
            this.InitializeComponent();
            // >> radpdfviewer-zoom-in-or-out-a-radfixeddocument-block_1-cs
            this.pdfViewer.ScaleFactor = 2;
            // << radpdfviewer-zoom-in-or-out-a-radfixeddocument-block_1-cs

            // >> radpdfviewer-zoom-in-or-out-a-radfixeddocument-block_2-cs
            this.pdfViewer.ScaleFactor = 0.5;
            // << radpdfviewer-zoom-in-or-out-a-radfixeddocument-block_2-cs
        }



    }
}