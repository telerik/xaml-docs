using System.Linq;
using System.Windows;
using Telerik.Documents.Fixed.Model.Navigation;

namespace WpfApplication.SamplesCS.PdfViewer
{
    public partial class Bookmarks : Window
    {
        public Bookmarks()
        {
            this.InitializeComponent();
            // >> radpdfviewer-bookmarks-block_2-cs
            BookmarkItem lastBookmarkItem = this.pdfViewer.Document.Bookmarks.LastOrDefault();
            // << radpdfviewer-bookmarks-block_2-cs

            // >> radpdfviewer-bookmarks-block_3-cs
            this.pdfViewer.CommandDescriptors.ActivateBookmarkItemCommandDescriptor.Command.Execute(lastBookmarkItem);
            // << radpdfviewer-bookmarks-block_3-cs

            // >> radpdfviewer-bookmarks-block_4-cs
            this.pdfViewer.CommandDescriptors.SyncCurrentBookmarkItemCommandDescriptor.Command.Execute(null);
            // << radpdfviewer-bookmarks-block_4-cs
        }



    }
}