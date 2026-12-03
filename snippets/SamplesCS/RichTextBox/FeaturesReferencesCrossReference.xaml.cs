using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Documents.Model;
using Telerik.Windows.Documents.Model.Fields;

namespace WpfApplication.SamplesCS.RichTextBox
{
    public partial class FeaturesReferencesCrossReference : Window
    {
        public FeaturesReferencesCrossReference()
        {
            this.InitializeComponent();
        }

        private readonly RadRichTextBox radRichTextBox = new RadRichTextBox();

        // >> radrichtextbox-features-references-cross-reference-block_1-cs
        public void InsertCrossReferenceToBookmark(string bookmarkName, ReferenceContentType contentType, bool insertAsHyperlink)
// << radrichtextbox-features-references-cross-reference-block_1-cs
        {
            this.radRichTextBox.InsertCrossReferenceToBookmark(bookmarkName, contentType, insertAsHyperlink);
        }

        // >> radrichtextbox-features-references-cross-reference-block_2-cs
    public void InsertCrossReferenceToHeading(Paragraph headingParagraph, ReferenceContentType contentType, bool insertAsHyperlink)
// << radrichtextbox-features-references-cross-reference-block_2-cs
        {
            this.radRichTextBox.InsertCrossReferenceToHeading(headingParagraph, contentType, insertAsHyperlink);
        }

        // >> radrichtextbox-features-references-cross-reference-block_3-cs
    public void InsertCrossReferenceToCaption(Paragraph captionParagraph, ReferenceContentType contentType, bool insertAsHyperlink)
// << radrichtextbox-features-references-cross-reference-block_3-cs
        {
            this.radRichTextBox.InsertCrossReferenceToCaption(captionParagraph, contentType, insertAsHyperlink);
        }

    }
}