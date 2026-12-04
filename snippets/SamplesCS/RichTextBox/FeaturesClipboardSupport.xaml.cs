using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Documents.Base;
using Telerik.Windows.Documents.FormatProviders.Txt;
using Telerik.Windows.Documents.Layout;
using Telerik.Windows.Documents.Model;
using Telerik.Windows.Documents.RichTextBoxCommands;

namespace WpfApplication.SamplesCS.RichTextBox
{
    public partial class FeaturesClipboardSupport : Window
    {
        public FeaturesClipboardSupport()
        {
            this.InitializeComponent();
        }

        private readonly RadRichTextBox radRichTextBox = new RadRichTextBox();

        private void UseClipboardCommands()
        {
// >> radrichtextbox-features-clipboard-support-block_1-cs

	this.radRichTextBox.Copy();
	this.radRichTextBox.Cut();
	this.radRichTextBox.Paste();
// << radrichtextbox-features-clipboard-support-block_1-cs
        }

        private void RegisterTextClipboardHandler()
        {
// >> radrichtextbox-features-clipboard-support-block_4-cs

    ClipboardEx.ClipboardHandlers.Clear();

    ClipboardHandler clipboardHandler = new ClipboardHandler();
        clipboardHandler.ClipboardDataFormat = DataFormats.Text;
    clipboardHandler.DocumentFormatProvider = new TxtFormatProvider();

        ClipboardEx.ClipboardHandlers.Add(clipboardHandler);
// << radrichtextbox-features-clipboard-support-block_4-cs
        }

// >> radrichtextbox-features-clipboard-support-block_6-cs

    private void RadRichTextBox_CommandExecuting(object sender, CommandExecutingEventArgs e)
        {
            if (e.Command is PasteCommand)
            {
                e.Cancel = true;
                // Obtain the document inside the clipboard
                RadDocument document = ClipboardEx.GetDocument().ToDocument();

                // Change it according to your needs
                document.Selection.SelectAll();
                RadDocumentEditor editor = new RadDocumentEditor(document);
                editor.ChangeFontSize(Unit.PointToDip(12));

                // Insert it in RadRichTextBox
                this.radRichTextBox.InsertFragment(new DocumentFragment(document));
            }
        }
        // << radrichtextbox-features-clipboard-support-block_6-cs

        // >> radrichtextbox-features-clipboard-support-block_8-cs

        public interface IExternalClipboard
        {
            bool ContainsFragment();
            DocumentFragment GetFragment();
            void SetFragment(DocumentFragment fragment);
        }
        // << radrichtextbox-features-clipboard-support-block_8-cs

        private void ConfigureExternalClipboard()
        {
        // >> radrichtextbox-features-clipboard-support-block_9-cs
        //ClipboardEx.ExternalClipboard = new RichTextExternalClipboard();
        // << radrichtextbox-features-clipboard-support-block_9-cs
        }

    }
}