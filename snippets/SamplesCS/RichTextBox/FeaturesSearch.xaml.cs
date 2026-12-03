using Telerik.Windows.Controls;
using System.Windows;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Windows.Media;
using Telerik.Windows.Documents;
using Telerik.Windows.Documents.Model;
using Telerik.Windows.Documents.TextSearch;
using Telerik.Windows.Documents.Layout;

namespace WpfApplication.SamplesCS.RichTextBox
{
    public partial class FeaturesSearch : Window
    {
        public FeaturesSearch()
        {
            this.InitializeComponent();
        }

        private readonly RadRichTextBox radRichTextBox = new RadRichTextBox();

        // >> radrichtextbox-features-search-block_1-cs
        private void SelectAllMatches(string toSearch)
        {
            this.radRichTextBox.Document.Selection.Clear(); // this clears the selection before processing
            DocumentTextSearch search = new DocumentTextSearch(this.radRichTextBox.Document);
            foreach (var textRange in search.FindAll(toSearch))
            {
                this.radRichTextBox.Document.Selection.AddSelectionStart(textRange.StartPosition);
                this.radRichTextBox.Document.Selection.AddSelectionEnd(textRange.EndPosition);
            }
        }
        // << radrichtextbox-features-search-block_1-cs

        private void EscapeSearchText(string toSearch)
        {
            // >> radrichtextbox-features-search-block_3-cs
            toSearch = Regex.Escape(toSearch);
            // << radrichtextbox-features-search-block_3-cs
        }

        private void FormatSelection()
        {
            // >> radrichtextbox-features-search-block_5-cs
            this.radRichTextBox.ChangeTextHighlightColor(Colors.LightGray);  // will highlight all selected words in LightGray
            this.radRichTextBox.ChangeFontSize(Unit.PointToDip(32));   // will increase the font size of the words to 30 DIP
            this.radRichTextBox.ChangeFontFamily(new FontFamily("Comic Sans MS")); // will change the font family of the spans, containing these words.
                                                                                   // << radrichtextbox-features-search-block_5-cs

            // >> radrichtextbox-features-search-block_7-cs
            this.radRichTextBox.Document.Selection.Clear();
            // << radrichtextbox-features-search-block_7-cs
        }

        // >> radrichtextbox-features-search-block_9-cs
        private void ReplaceAllMatches(string toSearch, string toReplaceWith)
        {
            this.radRichTextBox.Document.Selection.Clear(); // this clears the selection before processing
            DocumentTextSearch search = new DocumentTextSearch(this.radRichTextBox.Document);
            List<TextRange> rangesTrackingDocumentChanges = new List<TextRange>();
            foreach (var textRange in search.FindAll(toSearch))
            {
                TextRange newRange = new TextRange(new DocumentPosition(textRange.StartPosition, true), new DocumentPosition(textRange.EndPosition, true));
                rangesTrackingDocumentChanges.Add(newRange);
            }
            foreach (var textRange in rangesTrackingDocumentChanges)
            {
                this.radRichTextBox.Document.Selection.AddSelectionStart(textRange.StartPosition);
                this.radRichTextBox.Document.Selection.AddSelectionEnd(textRange.EndPosition);
                this.radRichTextBox.Insert(toReplaceWith);
                textRange.StartPosition.Dispose();
                textRange.EndPosition.Dispose();
            }
        }
        // << radrichtextbox-features-search-block_9-cs

    }
}