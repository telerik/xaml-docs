using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Documents.Model;
using Telerik.Windows.Documents.Model.Merging;

namespace WpfApplication.SamplesCS.RichTextBox
{
    public partial class FeaturesMergeDocumentsAppend : Window
    {
        public FeaturesMergeDocumentsAppend()
        {
            this.InitializeComponent();
        }

        private void AppendDocument(RadDocumentMerger merger, RadDocument sourceDocument)
        {
        // >> radrichtextbox-features-merge-documents-append-block_1-cs

        AppendDocumentOptions options = new AppendDocumentOptions();
        options.ConflictingStylesResolutionMode = ConflictingStylesResolutionMode.UseTargetStyle;
	options.FirstSourceSectionPropertiesResolutionMode = SectionPropertiesResolutionMode.Target;
	
	merger.AppendDocument(sourceDocument, options);
// << radrichtextbox-features-merge-documents-append-block_1-cs
        }

    }
}