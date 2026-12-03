using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.PdfViewer
{
    public partial class UiViewerModes : Window
    {
        public UiViewerModes()
        {
            this.InitializeComponent();
            // >> radpdfviewer-ui-viewer-modes-block_4-cs
            this.pdfViewer.Mode = Telerik.Windows.Documents.Fixed.UI.FixedDocumentViewerMode.TextSelection;
            // << radpdfviewer-ui-viewer-modes-block_4-cs
        }



    }
}