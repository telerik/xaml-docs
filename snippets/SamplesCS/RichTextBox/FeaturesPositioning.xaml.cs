using Telerik.Windows.Controls;
using System.Windows;
using System;
using System.Windows.Input;
using System.Windows.Media;
using Telerik.Windows.Documents;
using Telerik.Windows.Documents.Model;

namespace WpfApplication.SamplesCS.RichTextBox
{
    public partial class FeaturesPositioning : Window
    {
        public FeaturesPositioning()
        {
            this.InitializeComponent();
        }

        private readonly RadRichTextBox radRichTextBox = new RadRichTextBox();

        private void GetCurrentSpanText()
        {
        // >> radrichtextbox-features-positioning-block_1-cs
        string currentSpanText = this.radRichTextBox.Document.CaretPosition.GetCurrentSpan().Text;
// << radrichtextbox-features-positioning-block_1-cs
        }

        private void SetCaretWidth()
        {
// >> radrichtextbox-features-positioning-block_3-cs
	this.radRichTextBox.CaretWidthScaleFactor = 10;
// << radrichtextbox-features-positioning-block_3-cs
        }

        private void GetSpanTextAtPosition()
        {
// >> radrichtextbox-features-positioning-block_5-cs
	DocumentPosition position = new DocumentPosition(this.radRichTextBox.Document);
        string currentSpanText = position.GetCurrentSpan().Text;
        // << radrichtextbox-features-positioning-block_5-cs
        }

        private void GetCurrentParagraph()
        {
        // >> radrichtextbox-features-positioning-block_7-cs
        DocumentPosition documentPosition = radRichTextBox.Document.CaretPosition;
        Paragraph paragraph = documentPosition.GetCurrentParagraph();

        // << radrichtextbox-features-positioning-block_7-cs
        }

        private void GetCurrentInline()
        {
        // >> radrichtextbox-features-positioning-block_9-cs
        DocumentPosition documentPosition = radRichTextBox.Document.CaretPosition;
        Inline inline = documentPosition.GetCurrentInline();
        // << radrichtextbox-features-positioning-block_9-cs
        }

        private void GetCurrentWord()
        {
        // >> radrichtextbox-features-positioning-block_11-cs
        DocumentPosition documentPosition = radRichTextBox.Document.CaretPosition;
        string word = documentPosition.GetCurrentWord();
        // << radrichtextbox-features-positioning-block_11-cs
        }

        private void GetPositionFromPoint()
        {
        // >> radrichtextbox-features-positioning-block_13-cs
        Point position = GetMousePosition();
        DocumentPosition documentPosition = radRichTextBox.ActiveEditorPresenter.GetDocumentPositionFromViewPoint(position);
        // << radrichtextbox-features-positioning-block_13-cs
        }

        private void GetPointFromPosition()
        {
        // >> radrichtextbox-features-positioning-block_15-cs
        DocumentPosition documentPosition = radRichTextBox.Document.CaretPosition;
        Point position = radRichTextBox.ActiveEditorPresenter.GetViewPointFromDocumentPosition(documentPosition);
        // << radrichtextbox-features-positioning-block_15-cs
        }

        private Point GetMousePosition() => Mouse.GetPosition(this.radRichTextBox);

        // >> radrichtextbox-features-positioning-block_17-cs
        private void CaretPosition_LocationChanged(object sender, EventArgs e)
        {
            if (this.radRichTextBox.Document.CaretPosition.IsPositionInsideTable)
            {
                Table table = this.radRichTextBox.Document.CaretPosition.GetCurrentTable();
                table.Background = Colors.Red;
            }
        }
        // << radrichtextbox-features-positioning-block_17-cs

    }
}