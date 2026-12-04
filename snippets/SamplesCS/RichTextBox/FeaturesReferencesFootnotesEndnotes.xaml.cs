using Telerik.Windows.Controls;
using System.Windows;
using System.Linq;
using System.Windows.Media;
using Telerik.Windows.Documents.Model;
using Telerik.Windows.Documents.Model.Notes;

namespace WpfApplication.SamplesCS.RichTextBox
{
    public partial class FeaturesReferencesFootnotesEndnotes : Window
    {
        public FeaturesReferencesFootnotesEndnotes()
        {
            this.InitializeComponent();
        }

        private readonly RadRichTextBox radRichtextBox = new RadRichTextBox();

        public interface DummyInterface1
        {

            // >> radrichtextbox-features-references-footnotes-endnotes-block_1-cs
            public void InsertFootnote();

            public void InsertFootnote(Note footnote);

            public void InsertEndnote();

            public void InsertEndnote(Note endnote);
            // << radrichtextbox-features-references-footnotes-endnotes-block_1-cs
        }

        public abstract class DummyAbstractClass2
        {
            // >> radrichtextbox-features-references-footnotes-endnotes-block_2-cs
            public static Note CreateCustomMarkFootnote(string symbol, FontFamily fontFamily = null) { return null; }

            public static Note CreateCustomMarkEndnote(string symbol, FontFamily fontFamily = null) { return null; }

            public static Note CreateDefaultFootnote() { return null; }

            public static Note CreateDefaultEndnote() { return null; }
            // << radrichtextbox-features-references-footnotes-endnotes-block_2-cs
        }

        private void InsertCustomFootnote()
        {
            // >> radrichtextbox-features-references-footnotes-endnotes-block_3-cs
            Note note = Note.CreateCustomMarkFootnote("$", new FontFamily("Calibri"));
            this.radRichtextBox.InsertFootnote(note);
            // << radrichtextbox-features-references-footnotes-endnotes-block_3-cs
        }

        public interface DummyInterface3
        {
            // >> radrichtextbox-features-references-footnotes-endnotes-block_4-cs
            public void GoToNextFootnote();

            public void GoToPreviousFootnote();

            public void GoToNextEndnote();

            public void GoToPreviousEndnote();
            // << radrichtextbox-features-references-footnotes-endnotes-block_4-cs
        }

        private void ScrollToEndnote()
        {
            // >> radrichtextbox-features-references-footnotes-endnotes-block_5-cs
            EndnoteRangeStart noteRangeStart = this.radRichtextBox.Document.EnumerateChildrenOfType<EndnoteRangeStart>().FirstOrDefault();

            if (noteRangeStart != null)
            {
                this.radRichtextBox.ScrollToNote(noteRangeStart.Note);
            }
            // << radrichtextbox-features-references-footnotes-endnotes-block_5-cs
        }

    }
}