using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Controls.RichTextBoxUI;
using Telerik.Windows.Controls.RichTextBoxUI.Dialogs;
using Telerik.Windows.Documents.FormatProviders;
using Telerik.Windows.Documents.FormatProviders.Html;
using Telerik.Windows.Documents.FormatProviders.OpenXml.Docx;
using Telerik.Windows.Documents.FormatProviders.Pdf;
using Telerik.Windows.Documents.FormatProviders.Rtf;
using Telerik.Windows.Documents.FormatProviders.Txt;
using Telerik.Windows.Documents.FormatProviders.Xaml;
using Telerik.Windows.Documents.Proofing;
using Telerik.Windows.Documents.UI.Extensibility;
using Telerik.Windows.Documents.UI.Layers;

namespace WpfApplication.SamplesCS.RichTextBox
{
    public partial class Mef : Window
    {
        public Mef()
        {
            this.InitializeComponent();
        }

        private RadRichTextBox richTextBox = new RadRichTextBox();
        private RadRichTextBox radRichTextBox = new RadRichTextBox();

        private void SetSelectionMiniToolbar()
        {
// >> radrichtextbox-mef-block_1-cs
    this.richTextBox.SelectionMiniToolBar = new MyCustomSelectionMiniToolBar();
        // << radrichtextbox-mef-block_1-cs
        }

        // >> radrichtextbox-mef-block_3-cs
        [CustomInsertDateTimeDialog]
        public partial class CustomInsertDateTimeDialog : RadRichTextBoxWindow, IInsertDateTimeDialog
        // << radrichtextbox-mef-block_3-cs
        {
        }

        // >> radrichtextbox-mef-block_4-cs
        [CustomDocumentFormatProvider]

    public class DocFormatProvider : DocumentFormatProviderBase
    // << radrichtextbox-mef-block_4-cs
    {
    }

    // >> radrichtextbox-mef-block_5-cs
    [WordDictionaryMetadata("da-DK")]
    public class CustomDanishDictionary : IWordDictionary
// << radrichtextbox-mef-block_5-cs
    {
    }

        private void ConfigureComposition()
        {
    // >> radrichtextbox-mef-block_6-cs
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
    typeof(WatermarkSettingsDialog),
    typeof(PasteOptionsPopup),
    typeof(CheckBoxPropertiesDialog),
    typeof(DatePickerPropertiesDialog),
    typeof(DropDownListPropertiesDialog),
    typeof(PlainTextPropertiesDialog),
    typeof(RichTextPropertiesDialog),
    typeof(RepeatingSectionPropertiesDialog),
    typeof(PicturePropertiesDialog));
        // << radrichtextbox-mef-block_6-cs
        }

        private void ConfigureProvidersAndEditor()
        {
        // >> radrichtextbox-mef-block_8-cs
        DocumentFormatProvidersManager.AutomaticallyLoadFormatProviders = false;
	DocumentFormatProvidersManager.RegisterFormatProvider(new DocxFormatProvider());
// << radrichtextbox-mef-block_8-cs

// >> radrichtextbox-mef-block_9-cs
	this.radRichTextBox.UILayersBuilder = new UILayersBuilder();
// << radrichtextbox-mef-block_9-cs

// >> radrichtextbox-mef-block_10-cs
		this.radRichTextBox.IsSpellCheckingEnabled = false;
// << radrichtextbox-mef-block_10-cs

// >> radrichtextbox-mef-block_11-cs

		this.radRichTextBox.IsSpellCheckingEnabled = true;
		DocumentSpellChecker documentSpellChecker = this.radRichTextBox.SpellChecker as DocumentSpellChecker;
        documentSpellChecker.AutomaticallyLoadDefaultDictionaries = false;
// << radrichtextbox-mef-block_11-cs
        }

    }
}