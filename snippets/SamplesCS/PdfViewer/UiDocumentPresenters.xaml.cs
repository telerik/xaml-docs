using System.Windows;
using Telerik.Windows.Controls;
using Telerik.Windows.Documents.UI;

namespace WpfApplication.SamplesCS.PdfViewer
{
    public partial class UiDocumentPresenters : Window
    {
        private RadPdfViewer radPdfViewer;
        public UiDocumentPresenters()
        {
            this.InitializeComponent();

            // >> radpdfviewer-ui-document-presenters-block_1-cs
            this.radPdfViewer.FixedDocumentPresenter = this.radPdfViewer.GetRegisteredPresenter(FixedDocumentPresenterNames.FixedDocumentPagesPresenter);
            // << radpdfviewer-ui-document-presenters-block_1-cs

            // >> radpdfviewer-ui-document-presenters-block_2-cs
            this.radPdfViewer.FixedDocumentPresenter = this.radPdfViewer.GetRegisteredPresenter(FixedDocumentPresenterNames.FixedDocumentSinglePageViewPresenter);
            // << radpdfviewer-ui-document-presenters-block_2-cs
        }



    }
}