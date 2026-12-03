using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Documents.Model;
using Telerik.Windows.Documents.UI;
using Telerik.Windows.Documents.UI.Layers;

namespace WpfApplication.SamplesCS.RichTextBox
{
    public partial class FeaturesHeadersAndFooters : Window
    {
        public FeaturesHeadersAndFooters()
        {
            this.InitializeComponent();
        }

        private readonly RadRichTextBox radRichTextBox = new RadRichTextBox();

        private void ConfigureHeadersAndFooters(RadDocument radDocument, Section section)
        {
            // >> radrichtextbox-features-headers-and-footers-block_1-cs
            Header header = new Header() { Body = radDocument, IsLinkedToPrevious = false }; //radDocument represents the content of a Header, typically contains a few paragraphs
                                                                                             // << radrichtextbox-features-headers-and-footers-block_1-cs

            // >> radrichtextbox-features-headers-and-footers-block_2-cs
            section.Headers.Default = header;
            // << radrichtextbox-features-headers-and-footers-block_2-cs

            // >> radrichtextbox-features-headers-and-footers-block_3-cs
            this.radRichTextBox.UpdateHeader(this.radRichTextBox.Document.Sections.First, HeaderFooterType.Default, header);
            // << radrichtextbox-features-headers-and-footers-block_3-cs

            // >> radrichtextbox-features-headers-and-footers-block_4-cs
            this.radRichTextBox.Document.Sections.First.HasDifferentFirstPageHeaderFooter = true;
            //or
            this.radRichTextBox.Document.HasDifferentEvenAndOddHeadersFooters = true;
            // << radrichtextbox-features-headers-and-footers-block_4-cs

            // >> radrichtextbox-features-headers-and-footers-block_5-cs
            Footer footer = new Footer() { Body = radDocument, IsLinkedToPrevious = false }; //radDocument is an instance of RadDocument, representing the content of the footer.
                                                                                             // << radrichtextbox-features-headers-and-footers-block_5-cs

            // >> radrichtextbox-features-headers-and-footers-block_6-cs
            section.Footers.Default = footer;
            // << radrichtextbox-features-headers-and-footers-block_6-cs

            // >> radrichtextbox-features-headers-and-footers-block_7-cs
            this.radRichTextBox.UpdateFooter(this.radRichTextBox.Document.Sections.First, HeaderFooterType.Default, footer);
            // << radrichtextbox-features-headers-and-footers-block_7-cs

            // >> radrichtextbox-features-headers-and-footers-block_8-cs
            this.radRichTextBox.Document.Sections.First.HasDifferentFirstPageHeaderFooter = true;
            //or
            this.radRichTextBox.Document.HasDifferentEvenAndOddHeadersFooters = true;
            // << radrichtextbox-features-headers-and-footers-block_8-cs
        }

        // >> radrichtextbox-features-headers-and-footers-block_9-cs
        class CustomUILayerBuilder : UILayersBuilder
        {
            protected override void BuildUILayersOverride(IUILayerContainer uiLayerContainer)
            {
                base.BuildUILayersOverride(uiLayerContainer);
                uiLayerContainer.UILayers.Remove(DefaultUILayers.HeaderFooterLayer);
            }
        }
        // << radrichtextbox-features-headers-and-footers-block_9-cs

        private void ReplaceHeaderContents()
        {
            // >> radrichtextbox-features-headers-and-footers-block_10-cs
            foreach (Telerik.Windows.Documents.Model.Section section in this.radRichTextBox.Document.Sections)
            {
                if (!section.Headers.Default.IsEmpty)
                {
                    RadDocument radDocument = new RadDocument();
                    Section section1 = new Section();
                    Paragraph paragraph = new Paragraph();
                    Span span = new Span("Default");
                    paragraph.Inlines.Add(span);
                    section.Blocks.Add(paragraph);

                    RadDocument document = new RadDocument();
                    document.Sections.Add(section1);

                    section.Headers.Default.Body = document;
                }

                if (!section.Headers.First.IsEmpty)
                {
                    RadDocument radDocument = new RadDocument();
                    Section section1 = new Section();
                    Paragraph paragraph = new Paragraph();
                    Span span = new Span("First");
                    paragraph.Inlines.Add(span);
                    section.Blocks.Add(paragraph);

                    RadDocument document = new RadDocument();
                    document.Sections.Add(section1);

                    section.Headers.Default.Body = document;
                }

                if (!section.Headers.Even.IsEmpty)
                {
                    RadDocument radDocument = new RadDocument();
                    Section section1 = new Section();
                    Paragraph paragraph = new Paragraph();
                    Span span = new Span("Even");
                    paragraph.Inlines.Add(span);
                    section.Blocks.Add(paragraph);

                    RadDocument document = new RadDocument();
                    document.Sections.Add(section1);

                    section.Headers.Default.Body = document;
                }
            }
            // << radrichtextbox-features-headers-and-footers-block_10-cs
        }
    }
}