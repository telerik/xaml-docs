using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Documents.Model;
using Telerik.Windows.Documents.Model.Merging;

namespace WpfApplication.SamplesCS.RichTextBox
{
    public partial class FeaturesMergeDocumentsMerge : Window
    {
        public FeaturesMergeDocumentsMerge()
        {
            this.InitializeComponent();
        }

        private void InsertDocument(RadDocumentMerger merger, RadDocument sourceDocument)
        {
        // >> radrichtextbox-features-merge-documents-merge-block_1-cs

        InsertDocumentOptions options = new InsertDocumentOptions();
        options.ConflictingStylesResolutionMode = ConflictingStylesResolutionMode.UseTargetStyle;
	options.InsertLastParagraphMarker = false;
	
	merger.InsertDocument(sourceDocument, options);
// << radrichtextbox-features-merge-documents-merge-block_1-cs
        }

    }
}