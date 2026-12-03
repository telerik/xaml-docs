using System.Collections.Generic;
using System.Windows;
using Telerik.Documents.Fixed.Search;
using Telerik.Documents.Fixed.Text;
using Telerik.Windows.Controls;

namespace WpfApplication.SamplesCS.PdfViewer
{
    public partial class Find : Window
    {
        RadPdfViewer pdfViewer;
        public Find()
        {
            this.InitializeComponent();
            // >> radpdfviewer-find-block_1-cs
            string sampleText = "sample text";
            TextSearchOptions textSearchOptions =
                new TextSearchOptions(caseSensitive: false, useRegularExpression: false, wholeWordsOnly: true);

            SearchResult searchResult = this.pdfViewer.Find(sampleText, textSearchOptions);
            // << radpdfviewer-find-block_1-cs

            // >> radpdfviewer-find-block_2-cs
            IEnumerable<SearchResult> searchResult1 = this.pdfViewer.FindAll(sampleText, textSearchOptions);
            // << radpdfviewer-find-block_2-cs

            // >> radpdfviewer-find-block_3-cs
            SearchResult searchResult2 = this.pdfViewer.FindPrevious(sampleText, textSearchOptions);
            // << radpdfviewer-find-block_3-cs

            // >> radpdfviewer-find-block_4-cs
            if (searchResult != SearchResult.NotFound)
            {
                TextRange searchResultRange = searchResult.Range;
                string searchResultAsText = searchResult.Result;
            }
            // << radpdfviewer-find-block_4-cs

            // >> radpdfviewer-find-block_5-cs
            TextSearchOptions textSearchOptions2 =
                new TextSearchOptions(caseSensitive: false, useRegularExpression: false, wholeWordsOnly: false);
            // << radpdfviewer-find-block_5-cs
        }



    }
}