using Telerik.Windows.Controls;
using System.Windows;

using Telerik.Windows.Documents.Model;

namespace WpfApplication.SamplesCS.RichTextBox
{
    public partial class DocumentElementsFeaturesParagraph : Window
    {
        public DocumentElementsFeaturesParagraph()
        {
            this.InitializeComponent();
        }

        private void CreateParagraph()
        {
            // >> radrichtextbox-document-elements-features-paragraph-block_2-cs
            Section section = new Section();
            Paragraph paragraph = new Paragraph();
            section.Blocks.Add(paragraph);
            RadDocument document = new RadDocument();
            document.Sections.Add(section);

            this.radRichTextBox.Document = document;
            // << radrichtextbox-document-elements-features-paragraph-block_2-cs
        }


        private void CreateParagraphWithSpan()
        {
            // >> radrichtextbox-document-elements-features-paragraph-block_5-cs
            Section section = new Section();
            Paragraph paragraph = new Paragraph();
            Span span = new Span("Span declared in code-behind");
            paragraph.Inlines.Add(span);
            section.Blocks.Add(paragraph);
            RadDocument document = new RadDocument();
            document.Sections.Add(section);

            this.radRichTextBox.Document = document;
            // << radrichtextbox-document-elements-features-paragraph-block_5-cs
        }
    }
}