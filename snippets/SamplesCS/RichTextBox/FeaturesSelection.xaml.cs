using Telerik.Windows.Controls;
using System.Windows;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Media;
using Telerik.Windows.Documents;
using Telerik.Windows.Documents.Model;
using Telerik.Windows.Documents.Selection;
using Telerik.Windows.Documents.UI;
using Direction = Telerik.Windows.Documents.Selection.Direction;

namespace WpfApplication.SamplesCS.RichTextBox
{
    public partial class FeaturesSelection : Window
    {
        public FeaturesSelection()
        {
            this.InitializeComponent();
        }

        private void SetSelectionAppearance()
        {
            // >> radrichtextbox-features-selection-block_2-cs
            this.radRichTextBox.SelectionFill = new System.Windows.Media.SolidColorBrush(Colors.Red);
            this.radRichTextBox.SelectionFill.Opacity = 0.2;
            this.radRichTextBox.SelectionStroke = System.Windows.Media.Brushes.DarkRed;
            // << radrichtextbox-features-selection-block_2-cs
        }

        private void SelectCurrentWord()
        {
            // >> radrichtextbox-features-selection-block_4-cs
            DocumentPosition startPosition = new DocumentPosition(this.radRichTextBox.Document.CaretPosition);
            DocumentPosition endPosition = new DocumentPosition(startPosition);
            startPosition.MoveToCurrentWordStart();
            endPosition.MoveToCurrentWordEnd();
            this.radRichTextBox.Document.Selection.SetSelectionStart(startPosition);
            this.radRichTextBox.Document.Selection.AddSelectionEnd(endPosition);
            // << radrichtextbox-features-selection-block_4-cs
        }

        private void DeleteSelectedParagraph()
        {
            // >> radrichtextbox-features-selection-block_6-cs
            string selectedText = this.radRichTextBox.Document.Selection.GetSelectedText();

            if (selectedText.Contains("Test"))
            {
                this.radRichTextBox.Document.Selection.Clear();
                Paragraph currentParagraph = this.radRichTextBox.Document.CaretPosition.GetCurrentParagraph();

                this.radRichTextBox.Document.Selection.AddDocumentElementToSelection(currentParagraph);
                this.radRichTextBox.Delete(true);
            }
            // << radrichtextbox-features-selection-block_6-cs
        }

        private void ConfigureSelectedTable(Action SetTableProperties)
        {
            // >> radrichtextbox-features-selection-block_8-cs
            SelectionRange selectionRange = this.radRichTextBox.Document.Selection.Ranges.First();
            if (selectionRange.RangeType == SelectionRangeType.Table)
            {
                SetTableProperties();
            }
            // << radrichtextbox-features-selection-block_8-cs
        }

        private void SelectMatchingWords()
        {
            // >> radrichtextbox-features-selection-block_10-cs
            DocumentPosition position = new DocumentPosition(this.radRichTextBox.Document);
            do
            {
                //GetCurrentSpan().Text returns the word at the position
                string word = position.GetCurrentSpanBox().Text;
                if (word.Contains("RadRichTextBox"))
                {
                    DocumentPosition wordEndPosition = new DocumentPosition(position);
                    wordEndPosition.MoveToCurrentWordEnd();
                    this.radRichTextBox.Document.Selection.AddSelectionStart(position);
                    this.radRichTextBox.Document.Selection.AddSelectionEnd(wordEndPosition);

                }
            }
            while (position.MoveToNextWordStart());
            // << radrichtextbox-features-selection-block_10-cs
        }

        // >> radrichtextbox-features-selection-block_12-cs
        public class CustomSelectionHandler : KeyboardSelectionHandler
        {
            public CustomSelectionHandler(RadDocument document) : base(document)
            {
            }

            public override void MoveActiveEnd(NavigationUnit unit, Direction direction)
            {
                base.MoveActiveEnd(unit, direction);

                RadDocument document = this.Document;
                DocumentPosition position = document.CaretPosition;
                // update the document position
            }
        }
        // << radrichtextbox-features-selection-block_12-cs

        // >> radrichtextbox-features-selection-block_13-cs
        private void RadRichTextBox_Loaded(object sender, RoutedEventArgs e)
        {
            var documentPresenter = (DocumentPresenterBase)this.radRichTextBox.ActiveEditorPresenter;
            documentPresenter.KeyboardSelectionHandler = new CustomSelectionHandler(this.radRichTextBox.Document);
        }
        // << radrichtextbox-features-selection-block_13-cs

        // >> radrichtextbox-features-selection-block_14-cs
        public class CustomMouseSelectionHandler : MouseSelectionHandler
        {
            RadDocument currentDocument;
            private List<string> predefinedSingleClickWords;

            internal List<string> PredefinedSingleClickWords
            {
                get
                {
                    if (predefinedSingleClickWords == null)
                    {
                        predefinedSingleClickWords = new List<string>();
                    }
                    return predefinedSingleClickWords;
                }
            }

            public CustomMouseSelectionHandler(RadDocument document, DocumentPresenterBase presenter)
                : base(document, presenter)
            {
                currentDocument = document;
            }

            public override void RegisterDocumentMouseUp(SourceType source = SourceType.Mouse, Point? position = null)
            {
                base.RegisterDocumentMouseUp(source, position);
                TrySelectWordUnderMouse();
            }

            public bool TrySelectWordUnderMouse()
            {
                var position = currentDocument.CaretPosition;
                var clickedInlineBox = position.GetCurrentInlineBox();

                if (predefinedSingleClickWords.Any(x => x.ToLower().Equals(clickedInlineBox.Text.ToLower())))
                {
                    DocumentPosition startPosition = new DocumentPosition(position);
                    DocumentPosition endPosition = new DocumentPosition(startPosition);
                    startPosition.MoveToCurrentWordStart();
                    endPosition.MoveToCurrentWordEnd();
                    this.currentDocument.Selection.SetSelectionStart(startPosition);
                    this.currentDocument.Selection.AddSelectionEnd(endPosition);
                    return true;
                }
                return false;
            }

            // Below you can see other methods that can be overridden:

            protected override void RegisterDocumentMultipleMouseDown(bool ctrlPressed, bool shiftPressed, Point position)
            {
                base.RegisterDocumentMultipleMouseDown(ctrlPressed, shiftPressed, position);
            }

            public override void RegisterDocumentMouseRightButtonDown(UIElement originalSource, SourceType source = SourceType.Mouse)
            {
                base.RegisterDocumentMouseRightButtonDown(originalSource, source);
            }

            public override void RegisterDocumentMouseDown(bool ctrlPressed, bool shiftPressed, Point position, UIElement originalSource = null, SourceType source = SourceType.Mouse)
            {
                base.RegisterDocumentMouseDown(ctrlPressed, shiftPressed, position, originalSource, source);
            }

            public override void RegisterDocumentMouseMove(Point position, SourceType source = SourceType.Mouse)
            {
                base.RegisterDocumentMouseMove(position, source);
            }

            protected override void RegisterDocumentSingleMouseDown(bool ctrlPressed, bool shiftPressed, Point position, UIElement originalSource)
            {
                base.RegisterDocumentSingleMouseDown(ctrlPressed, shiftPressed, position, originalSource);
            }
        }
        // << radrichtextbox-features-selection-block_14-cs

        private sealed class MouseSelectionExample
        {
            // >> radrichtextbox-features-selection-block_15-cs
            private void RadRichTextBox_Loaded(object sender, RoutedEventArgs e)
            {
                UpdateMouseSelectionHandler((RadRichTextBox)sender);
            }

            private void RadRichTextBox_DocumentChanged(object sender, EventArgs e)
            {
                UpdateMouseSelectionHandler((RadRichTextBox)sender);
            }

            private void UpdateMouseSelectionHandler(RadRichTextBox rtb)
            {
                var presenter = rtb.ActiveEditorPresenter as DocumentPresenterBase;
                if (presenter != null)
                {
                    var selectionHandler = new CustomMouseSelectionHandler(rtb.Document, presenter);
                    selectionHandler.PredefinedSingleClickWords.Add("Telerik");
                    selectionHandler.PredefinedSingleClickWords.Add("Microsoft");
                    selectionHandler.PredefinedSingleClickWords.Add("NET");
                    presenter.MouseSelectionHandler = selectionHandler;
                }
            }
            // << radrichtextbox-features-selection-block_15-cs
        }

    }
}