using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Documents.Model;

namespace WpfApplication.SamplesCS.RichTextBox
{
    public partial class GettingStartedFeaturesFormattingApi : Window
    {
        public GettingStartedFeaturesFormattingApi()
        {
            this.InitializeComponent();
        }

        // >> radrichtextbox-getting-started-features-formatting-api-block_2-cs
        private void BoldButton_Click(object sender, RoutedEventArgs e)
        {
            this.radRichTextBox.ToggleBold();
        }
        // << radrichtextbox-getting-started-features-formatting-api-block_2-cs

        private void InsertAndCopyFragments(DocumentFragment fragment, RadDocument radDocument)
        {
            // >> radrichtextbox-getting-started-features-formatting-api-block_4-cs
            this.radRichTextBox.ActiveDocumentEditor.Insert("text");
            // << radrichtextbox-getting-started-features-formatting-api-block_4-cs

            // >> radrichtextbox-getting-started-features-formatting-api-block_6-cs
            this.radRichTextBox.InsertFragment(fragment);
            // << radrichtextbox-getting-started-features-formatting-api-block_6-cs

            // >> radrichtextbox-getting-started-features-formatting-api-block_7-cs
            DocumentFragment fragmentFromDocument = new DocumentFragment(radDocument);
            // << radrichtextbox-getting-started-features-formatting-api-block_7-cs

            // >> radrichtextbox-getting-started-features-formatting-api-block_9-cs
            DocumentFragment fragmentFromSelection = radDocument.Selection.CopySelectedDocumentElements();
            // << radrichtextbox-getting-started-features-formatting-api-block_9-cs
        }

    }
}