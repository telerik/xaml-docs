using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Documents.Model;

namespace WpfApplication.SamplesCS.RichTextBox
{
    public partial class DocumentElementsFeaturesBreak : Window
    {
        public DocumentElementsFeaturesBreak()
        {
            this.InitializeComponent();
        }

        private RadRichTextBox richTextBox = new RadRichTextBox();

        private void InsertBreak()
        {
            // >> radrichtextbox-document-elements-features-break-block_1-cs
            // inserting a break in the Section object directly
            Section section = new Section();
            Paragraph paragraph = new Paragraph();
            Break br = new Break(BreakType.PageBreak);
            paragraph.Inlines.Add(br);
            section.Blocks.Add(paragraph);

            // inserting a break at the caret position using RadDocumentEditor
            var editor = new RadDocumentEditor(this.richTextBox.Document);
            editor.InsertPageBreak();
            // << radrichtextbox-document-elements-features-break-block_1-cs

            // >> radrichtextbox-document-elements-features-break-block_3-cs
            br.BreakType = BreakType.LineBreak;
            // << radrichtextbox-document-elements-features-break-block_3-cs
        }

    }
}