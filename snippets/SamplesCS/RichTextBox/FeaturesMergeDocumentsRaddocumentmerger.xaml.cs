using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Documents.Model;
using Telerik.Windows.Documents.Model.Merging;

namespace WpfApplication.SamplesCS.RichTextBox
{
    public partial class FeaturesMergeDocumentsRaddocumentmerger : Window
    {
        public FeaturesMergeDocumentsRaddocumentmerger()
        {
            this.InitializeComponent();
        }

        private void CreateMerger(RadDocument targetDocument)
        {
        // >> radrichtextbox-features-merge-documents-raddocumentmerger-block_1-cs

        RadDocumentMerger merger = new RadDocumentMerger(targetDocument);
        // << radrichtextbox-features-merge-documents-raddocumentmerger-block_1-cs
        }

    }
}