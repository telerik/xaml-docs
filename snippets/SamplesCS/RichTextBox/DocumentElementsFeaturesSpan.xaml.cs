using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Documents.Model;

namespace WpfApplication.SamplesCS.RichTextBox
{
    public partial class DocumentElementsFeaturesSpan : Window
    {
        public DocumentElementsFeaturesSpan()
        {
            this.InitializeComponent();
        }

        private void AddSpan()
        {
        // >> radrichtextbox-document-elements-features-span-block_2-cs
        Section section = new Section();
        Paragraph paragraph = new Paragraph();
        Span span = new Span("Span declared in code-behind");
        paragraph.Inlines.Add(span );
	section.Blocks.Add(paragraph );
	this.radRichTextBox.Document.Sections.Add(section );
// << radrichtextbox-document-elements-features-span-block_2-cs
        }

        private void SetSpanText()
        {
// >> radrichtextbox-document-elements-features-span-block_5-cs
	Span span = new Span();
        span.Text = "Thank you for choosing Telerik RadRichTextBox!";
// << radrichtextbox-document-elements-features-span-block_5-cs
        }

    }
}