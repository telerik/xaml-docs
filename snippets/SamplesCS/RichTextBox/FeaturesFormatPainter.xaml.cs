using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Documents;
using Telerik.Windows.Documents.Model;

namespace WpfApplication.SamplesCS.RichTextBox
{
    public partial class FeaturesFormatPainter : Window
    {
        public FeaturesFormatPainter()
        {
            this.InitializeComponent();
        }

        private readonly RadRichTextBox radRichTextBox = new RadRichTextBox();

        private void CopyAndPasteFormatting()
        {
            // >> radrichtextbox-features-format-painter-block_1-cs

            this.radRichTextBox.CopyFormatting();

            DocumentPosition start = new DocumentPosition(this.radRichTextBox.Document.CaretPosition);
            DocumentPosition end = new DocumentPosition(start);

            start.MoveToFirstPositionInDocument();
            end.MoveToEndOfDocumentElement(start.GetCurrentParagraphBox().AssociatedParagraph);

            this.radRichTextBox.Document.Selection.SetSelectionStart(start);
            this.radRichTextBox.Document.Selection.AddSelectionEnd(end);

            this.radRichTextBox.PasteFormatting();
            // << radrichtextbox-features-format-painter-block_1-cs
        }

    }
}