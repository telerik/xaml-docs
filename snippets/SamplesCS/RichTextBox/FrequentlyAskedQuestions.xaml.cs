using Telerik.Windows.Controls;
using System.Windows;
using System.Windows.Media;
using Telerik.Windows.Documents.FormatProviders.Html;
using Telerik.Windows.Documents.FormatProviders.Xaml;
using Telerik.Windows.Documents.Model;

namespace WpfApplication.SamplesCS.RichTextBox
{
    public partial class FrequentlyAskedQuestions : Window
    {
        public FrequentlyAskedQuestions()
        {
            this.InitializeComponent();
        }

        private void SetDefaultStyle()
        {
            // >> radrichtextbox-frequently-asked-questions-block_2-cs
            this.radRichTextBox1.FontFamily = new FontFamily("Comic Sans MS");
            this.radRichTextBox1.FontSize = Unit.PointToDip(12);
            this.radRichTextBox1.FontStyle = FontStyles.Italic;
            this.radRichTextBox1.FontWeight = FontWeights.Bold;
            this.radRichTextBox1.Foreground = Brushes.Red;
            this.radRichTextBox1.DocumentInheritsDefaultStyleSettings = true;
            // << radrichtextbox-frequently-asked-questions-block_2-cs
        }

        // >> radrichtextbox-frequently-asked-questions-block_3-cs
        public string GetXAML(RadDocument document)
        {
            XamlFormatProvider provider = new XamlFormatProvider();
            return provider.Export(document);
        }
        // << radrichtextbox-frequently-asked-questions-block_3-cs

        // >> radrichtextbox-frequently-asked-questions-block_4-cs
        public RadDocument ImportHtml(string content)
        {
            HtmlFormatProvider provider = new HtmlFormatProvider();
            return provider.Import(content);
        }
        // << radrichtextbox-frequently-asked-questions-block_4-cs

        private void InsertText(string textToInsert)
        {
            // >> radrichtextbox-frequently-asked-questions-block_5-cs
            this.radRichTextBox.Insert(textToInsert);
            // << radrichtextbox-frequently-asked-questions-block_5-cs
        }

        private void SetPadding()
        {
            // >> radrichtextbox-frequently-asked-questions-block_7-cs
            this.editor.Padding = new Thickness(0, 20, 100, 60);
            // << radrichtextbox-frequently-asked-questions-block_7-cs
        }

        private void SetPageMargin()
        {
            // >> radrichtextbox-frequently-asked-questions-block_9-cs
            this.editor.Document.LayoutMode = DocumentLayoutMode.Paged;
            this.editor.Document.SectionDefaultPageMargin = new Telerik.Windows.Documents.Layout.Padding(0, 20, 100, 60);
            // << radrichtextbox-frequently-asked-questions-block_9-cs
        }

    }
}