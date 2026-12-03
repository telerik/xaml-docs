using Telerik.Windows.Controls;
using System.Windows;
using System.Collections.Generic;
using System.Linq;
using Telerik.Windows.Documents;
using Telerik.Windows.Documents.Layout;
using Telerik.Windows.Documents.Model;

namespace WpfApplication.SamplesCS.RichTextBox
{
    public partial class FeaturesDocumentElementsBookmarks : Window
    {
        public FeaturesDocumentElementsBookmarks()
        {
            this.InitializeComponent();
        }

        private readonly RadRichTextBox radRichTextBox = new RadRichTextBox();
        private readonly Dictionary<string, string> bookmarksToContent = new Dictionary<string, string>();

        // >> radrichtextbox-features-document-elements-bookmarks-block_1-cs
        private void ReplaceContentOfBookmark(string bookmarkName)
        {
            BookmarkRangeStart bookmark = this.radRichTextBox.Document.GetBookmarkByName(bookmarkName);
            this.radRichTextBox.Document.Selection.SelectAnnotationRange(bookmark);
            this.radRichTextBox.Delete(false);
            this.radRichTextBox.Insert(bookmarksToContent[bookmarkName]);
        }
        // << radrichtextbox-features-document-elements-bookmarks-block_1-cs

        // >> radrichtextbox-features-document-elements-bookmarks-block_2-cs
        private void ChangeAllBookmarks(RadRichTextBox radRichTextBox)
        {
            BookmarkRangeStart[] bookmarks = this.radRichTextBox.Document.GetAllBookmarks().ToArray<BookmarkRangeStart>();
            DocumentPosition start = new DocumentPosition(radRichTextBox.Document);
            DocumentPosition end = new DocumentPosition(radRichTextBox.Document);
            foreach (BookmarkRangeStart item in bookmarks)
            {
                radRichTextBox.Document.GoToBookmark(item);

                start.MoveToInline(item.FirstLayoutBox as InlineLayoutBox, 0);
                end.MoveToInline(item.End.FirstLayoutBox as InlineLayoutBox, 0);
                start.MoveToNextInline();
                radRichTextBox.Document.Selection.SetSelectionStart(start);
                radRichTextBox.Document.Selection.AddSelectionEnd(end);

                radRichTextBox.Delete(false);

                radRichTextBox.Insert(bookmarksToContent[item.Name]);
            }
        }
        // << radrichtextbox-features-document-elements-bookmarks-block_2-cs

    }
}