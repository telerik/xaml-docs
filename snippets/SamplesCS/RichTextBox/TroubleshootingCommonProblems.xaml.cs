using Telerik.Windows.Controls;
using System.Windows;
using System.Threading;
using Telerik.Windows.Controls.RichTextBoxUI;
using Telerik.Windows.Controls.RichTextBoxUI.Dialogs;
using Telerik.Windows.Documents.FormatProviders.Html;
using Telerik.Windows.Documents.FormatProviders.OpenXml.Docx;
using Telerik.Windows.Documents.FormatProviders.Pdf;
using Telerik.Windows.Documents.FormatProviders.Rtf;
using Telerik.Windows.Documents.FormatProviders.Txt;
using Telerik.Windows.Documents.FormatProviders.Xaml;
using RadEn_USDictionary = Telerik.Windows.Documents.Proofing.RadEn_USDictionary;

namespace WpfApplication.SamplesCS.RichTextBox
{
    public partial class TroubleshootingCommonProblems : Window
    {
        public TroubleshootingCommonProblems()
        {
            this.InitializeComponent();
        }

        private void ConfigureComposition()
        {
            // >> radrichtextbox-troubleshooting-common-problems-block_1-cs
            RadCompositionInitializer.Catalog = new TypeCatalog(
            // format providers
            typeof(XamlFormatProvider),
                typeof(RtfFormatProvider),
                typeof(DocxFormatProvider),
                typeof(PdfFormatProvider),
                typeof(HtmlFormatProvider),
                typeof(TxtFormatProvider),

            // mini toolbars
            typeof(SelectionMiniToolBar),
                typeof(ImageMiniToolBar),

            // context menu
            typeof(Telerik.Windows.Controls.RichTextBoxUI.ContextMenu),

            // the default English spellchecking dictionary
            typeof(RadEn_USDictionary),

            // dialogs
            typeof(AddNewBibliographicSourceDialog),
                typeof(ChangeEditingPermissionsDialog),
                typeof(CodeFormattingDialog),
                typeof(EditCustomDictionaryDialog),
                typeof(FindReplaceDialog),
                typeof(FloatingBlockPropertiesDialog),
                typeof(FontPropertiesDialog),
                typeof(ImageEditorDialog),
                typeof(InsertCaptionDialog),
                typeof(InsertCrossReferenceWindow),
                typeof(InsertDateTimeDialog),
                typeof(InsertTableDialog),
                typeof(InsertTableOfContentsDialog),
                typeof(ManageBibliographicSourcesDialog),
                typeof(ManageBookmarksDialog),
                typeof(ManageStylesDialog),
                typeof(NotesDialog),
                typeof(ProtectDocumentDialog),
                typeof(RadInsertHyperlinkDialog),
                typeof(RadInsertSymbolDialog),
                typeof(RadParagraphPropertiesDialog),
                typeof(SectionColumnsDialog),
                typeof(SetNumberingValueDialog),
                typeof(SpellCheckingDialog),
                typeof(StyleFormattingPropertiesDialog),
                typeof(TableBordersDialog),
                typeof(TablePropertiesDialog),
                typeof(TabStopsPropertiesDialog),
                typeof(UnprotectDocumentDialog),
                typeof(WatermarkSettingsDialog)

                );
            // << radrichtextbox-troubleshooting-common-problems-block_1-cs
        }

        // >> radrichtextbox-troubleshooting-common-problems-block_2-cs

        Thread thread = new Thread(() =>
        {
            // Thread logic
            System.Windows.Threading.Dispatcher.CurrentDispatcher.BeginInvokeShutdown(System.Windows.Threading.DispatcherPriority.Normal);
        });
        // << radrichtextbox-troubleshooting-common-problems-block_2-cs

    }
}