using Telerik.Windows.Controls;
using System.Windows;
using System.Linq;
using Telerik.Windows.Documents.Model;

namespace WpfApplication.SamplesCS.RichTextBox
{
    public partial class FeaturesReadOnlyRanges : Window
    {
        public FeaturesReadOnlyRanges()
        {
            this.InitializeComponent();
        }

        private readonly RadRichTextBox radRichTextBox = new RadRichTextBox();

        private void InsertReadOnlyRange()
        {
            // >> radrichtextbox-features-read-only-ranges-block_1-cs
            this.radRichTextBox.InsertReadOnlyRange();
            // << radrichtextbox-features-read-only-ranges-block_1-cs
        }

        private void CreateReadOnlyRange()
        {
            // >> radrichtextbox-features-read-only-ranges-block_3-cs
            RadDocument document = new RadDocument();
            Section section = new Section();
            Paragraph paragraph = new Paragraph();
            Span span = new Span("Content prior range[");
            Span span2 = new Span("]Content after range");
            Span readOnlyContent = new Span("READ ONLY");

            ReadOnlyRangeStart rangeStart = new ReadOnlyRangeStart();
            ReadOnlyRangeEnd rangeEnd = new ReadOnlyRangeEnd();
            rangeEnd.PairWithStart(rangeStart);

            paragraph.Inlines.Add(span);
            paragraph.Inlines.Add(rangeStart);
            paragraph.Inlines.Add(readOnlyContent);
            paragraph.Inlines.Add(rangeEnd);
            paragraph.Inlines.Add(span2);

            section.Blocks.Add(paragraph);
            document.Sections.Add(section);
            // << radrichtextbox-features-read-only-ranges-block_3-cs
        }

        private void DeleteReadOnlyRange()
        {
            // >> radrichtextbox-features-read-only-ranges-block_5-cs
            this.radRichTextBox.DeleteReadOnlyRange();
            // << radrichtextbox-features-read-only-ranges-block_5-cs

            // >> radrichtextbox-features-read-only-ranges-block_7-cs
            ReadOnlyRangeStart start = this.radRichTextBox.Document.EnumerateChildrenOfType<ReadOnlyRangeStart>().Where(x => x.Tag == "ReadOnly").FirstOrDefault();
            if (start != null)
            {
                this.radRichTextBox.DeleteReadOnlyRange(start);
            }
            // << radrichtextbox-features-read-only-ranges-block_7-cs
        }

    }
}