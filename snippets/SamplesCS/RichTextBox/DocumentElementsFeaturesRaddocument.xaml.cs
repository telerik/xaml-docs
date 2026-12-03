using Telerik.Windows.Controls;
using System.Windows;
using System;

using System.IO;
using Telerik.Windows.Documents.Model;

using Telerik.Windows.Documents;

namespace WpfApplication.SamplesCS.RichTextBox
{
    public partial class DocumentElementsFeaturesRaddocument : Window
    {
        public DocumentElementsFeaturesRaddocument()
        {
            this.InitializeComponent();
        }

        private void AddSection()
        {
            // >> radrichtextbox-document-elements-features-raddocument-block_2-cs
            Section section = new Section();
            this.radRichTextBox.Document.Sections.Add(section);
            // << radrichtextbox-document-elements-features-raddocument-block_2-cs
        }


        private void InsertSectionBreak()
        {
            // >> radrichtextbox-document-elements-features-raddocument-block_4-cs
            this.radRichTextBox.InsertSectionBreak(SectionBreakType.NextPage);
            // << radrichtextbox-document-elements-features-raddocument-block_4-cs
        }


        private void CreateDocument()
        {
            // >> radrichtextbox-document-elements-features-raddocument-block_6-cs
            RadDocument document = new RadDocument();
            Section section = new Section();

            Paragraph paragraph1 = new Paragraph();
            Stream stream = Application.GetResourceStream(new Uri(@"/RadRichTextBox-Getting-Started;component/Images/RadRichTextBox.png", UriKind.RelativeOrAbsolute)).Stream;
            Size size = new Size(236, 50);
            ImageInline imageInline = new ImageInline(stream, size, "png");
            paragraph1.Inlines.Add(imageInline);
            section.Blocks.Add(paragraph1);

            Paragraph paragraph2 = new Paragraph();
            paragraph2.TextAlignment = Telerik.Windows.Documents.Layout.RadTextAlignment.Center;
            Span span1 = new Span("Thank you for choosing Telerik");
            paragraph2.Inlines.Add(span1);

            Span span2 = new Span();
            span2.Text = " RadRichTextBox!";
            span2.FontWeight = FontWeights.Bold;
            paragraph2.Inlines.Add(span2);
            section.Blocks.Add(paragraph2);

            Paragraph paragraph3 = new Paragraph();
            Span span3 = new Span("RadRichTextBox");
            span3.FontWeight = FontWeights.Bold;
            paragraph3.Inlines.Add(span3);

            Span span4 = new Span(" is a control that is able to display and edit rich-text content including formatted text arranged in pages, paragraphs, spans (runs) etc.");
            paragraph3.Inlines.Add(span4);
            section.Blocks.Add(paragraph3);

            document.Sections.Add(section);

            this.radRichTextBox.Document = document;
            // << radrichtextbox-document-elements-features-raddocument-block_6-cs
        }


    }
}