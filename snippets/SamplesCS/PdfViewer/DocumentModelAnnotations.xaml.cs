using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Documents.Fixed.Model.Annotations.EventArgs;
using Telerik.Documents.Fixed.Model.Annotations;
using Telerik.Documents.Fixed.Model.Actions;
using System.Diagnostics;
using Telerik.Documents.Fixed.Model;
using System.Collections.Generic;
using Telerik.Documents.Fixed.Model.Navigation;
using System.Linq;

namespace WpfApplication.SamplesCS.PdfViewer
{
    public partial class DocumentModelAnnotations : Window
    {
        private RadPdfViewer pdfViewer;

        public DocumentModelAnnotations()
        {
            this.InitializeComponent();
            // >> radpdfviewer-document-model-annotations-block_6-cs
            Destination destination = new Location() { Page = this.pdfViewer.Document.Pages[2], Left = 0, Top = 0, Zoom = 1 };
            this.pdfViewer.GoToDestination(destination);
            // << radpdfviewer-document-model-annotations-block_6-cs
        }

        // >> radpdfviewer-document-model-annotations-block_1-cs
        private void viewer_AnnotationClicked(object sender, AnnotationEventArgs e)
        {
            Link l = e.Annotation as Link;
            if (l == null)
            {
                return;
            }
            UriAction a = l.Actions.FirstOrDefault(x => x is UriAction) as UriAction;
            if (a == null)
            {
                return;
            }
            MessageBox.Show(a.Uri.ToString());
            e.Handled = true;
        }
        // << radpdfviewer-document-model-annotations-block_1-cs

        // >> radpdfviewer-document-model-annotations-block_2-cs
        private void RadPdfViewer_HyperlinkClicked(object sender, Telerik.Windows.Documents.Fixed.HyperlinkClickedEventArgs e)
        {
            if (e.Url.EndsWith("exe"))
            {
                e.Handled = true;
                MessageBoxResult Result = MessageBox.Show("You are about to open an executable file. Do you want to proceed?", "Possible unsafe link", MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (Result == MessageBoxResult.Yes)
                {
                    Process.Start(new ProcessStartInfo()
                    {
                        FileName = e.Url,
                        UseShellExecute = true
                    });
                }
            }
        }
        // << radpdfviewer-document-model-annotations-block_2-cs

        // >> radpdfviewer-document-model-annotations-block_3-cs
        private IEnumerable<Link> GetAllLinks(RadFixedDocument document)
        {
            foreach (Annotation a in document.Annotations)
            {
                Link l = a as Link;
                if (l != null)
                {
                    yield return l;
                }
            }
        }
        // << radpdfviewer-document-model-annotations-block_3-cs

        // >> radpdfviewer-document-model-annotations-block_4-cs
        private IEnumerable<Destination> GetAllBookmarks(RadFixedDocument document)
        {
            foreach (Annotation a in document.Annotations)
            {
                Link l = a as Link;
                if (l != null && l.Destination != null)
                {
                    yield return l.Destination;
                }
            }
        }
        // << radpdfviewer-document-model-annotations-block_4-cs

        // >> radpdfviewer-document-model-annotations-block_5-cs
        private void GoToDestination(Destination destination)
        {
            this.pdfViewer.GoToDestination(destination);
        }
        // << radpdfviewer-document-model-annotations-block_5-cs



    }
}