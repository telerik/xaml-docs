Imports Telerik.Windows.Controls
Imports Telerik.Windows.Controls.RichTextBoxUI
Imports Telerik.Windows.Controls.RichTextBoxUI.Dialogs
Imports Telerik.Windows.Documents.FormatProviders
Imports Telerik.Windows.Documents.FormatProviders.Html
Imports Telerik.Windows.Documents.FormatProviders.OpenXml.Docx
Imports Telerik.Windows.Documents.FormatProviders.Pdf
Imports Telerik.Windows.Documents.FormatProviders.Rtf
Imports Telerik.Windows.Documents.FormatProviders.Txt
Imports Telerik.Windows.Documents.FormatProviders.Xaml
Imports Telerik.Windows.Documents.Proofing
Imports Telerik.Windows.Documents.UI.Extensibility
Imports Telerik.Windows.Documents.UI.Layers

Namespace WpfApplication.SamplesCS.RichTextBox
    Public Partial Class Mef
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private richTextBox As RadRichTextBox = New RadRichTextBox()
        Private radRichTextBox As RadRichTextBox = New RadRichTextBox()

        Private Sub SetSelectionMiniToolbar()
            ' >> radrichtextbox-mef-block_2-vb
            richTextBox.SelectionMiniToolBar = New MyCustomSelectionMiniToolBar()
            ' << radrichtextbox-mef-block_2-vb
        End Sub

        ' >> radrichtextbox-mef-block_3-vb
        <CustomInsertDateTimeDialog>
        ' << radrichtextbox-mef-block_3-vb
        Public Partial Class CustomInsertDateTimeDialog
            Inherits RadRichTextBoxWindow
            Implements IInsertDateTimeDialog
        End Class

        ' >> radrichtextbox-mef-block_4-vb
        <CustomDocumentFormatProvider>

        ' << radrichtextbox-mef-block_4-vb
        Public Class DocFormatProvider
            Inherits DocumentFormatProviderBase
        End Class

        ' >> radrichtextbox-mef-block_5-vb
        <WordDictionaryMetadata("da-DK")>
        ' << radrichtextbox-mef-block_5-vb
        Public Class CustomDanishDictionary
            Inherits IWordDictionary
        End Class

        Private Sub ConfigureComposition()
            ' >> radrichtextbox-mef-block_7-vb
            ' format providers

            ' mini toolbars

            ' context menu

            ' the default English spellchecking dictionary

            ' dialogs 
            RadCompositionInitializer.Catalog = New TypeCatalog(GetType(XamlFormatProvider), GetType(RtfFormatProvider), GetType(DocxFormatProvider), GetType(PdfFormatProvider), GetType(HtmlFormatProvider), GetType(TxtFormatProvider), GetType(SelectionMiniToolBar), GetType(ImageMiniToolBar), GetType(Telerik.Windows.Controls.RichTextBoxUI.ContextMenu), GetType(RadEn_USDictionary), GetType(AddNewBibliographicSourceDialog), GetType(ChangeEditingPermissionsDialog), GetType(CodeFormattingDialog), GetType(EditCustomDictionaryDialog), GetType(FindReplaceDialog), GetType(FloatingBlockPropertiesDialog), GetType(FontPropertiesDialog), GetType(ImageEditorDialog), GetType(InsertCaptionDialog), GetType(InsertCrossReferenceWindow), GetType(InsertDateTimeDialog), GetType(InsertTableDialog), GetType(InsertTableOfContentsDialog), GetType(ManageBibliographicSourcesDialog), GetType(ManageBookmarksDialog), GetType(ManageStylesDialog), GetType(NotesDialog), GetType(ProtectDocumentDialog), GetType(RadInsertHyperlinkDialog), GetType(RadInsertSymbolDialog), GetType(RadParagraphPropertiesDialog), GetType(SectionColumnsDialog), GetType(SetNumberingValueDialog), GetType(SpellCheckingDialog), GetType(StyleFormattingPropertiesDialog), GetType(TableBordersDialog), GetType(TablePropertiesDialog), GetType(TabStopsPropertiesDialog), GetType(UnprotectDocumentDialog), GetType(WatermarkSettingsDialog), GetType(PasteOptionsPopup), GetType(CheckBoxPropertiesDialog), GetType(DatePickerPropertiesDialog), GetType(DropDownListPropertiesDialog), GetType(PlainTextPropertiesDialog), GetType(RichTextPropertiesDialog), GetType(RepeatingSectionPropertiesDialog), GetType(PicturePropertiesDialog))
            ' << radrichtextbox-mef-block_7-vb
        End Sub

        Private Sub ConfigureProvidersAndEditor()
            ' >> radrichtextbox-mef-block_8-vb
            DocumentFormatProvidersManager.AutomaticallyLoadFormatProviders = False
            DocumentFormatProvidersManager.RegisterFormatProvider(New DocxFormatProvider())
            ' << radrichtextbox-mef-block_8-vb

            ' >> radrichtextbox-mef-block_9-vb
            radRichTextBox.UILayersBuilder = New UILayersBuilder()
            ' << radrichtextbox-mef-block_9-vb

            ' >> radrichtextbox-mef-block_10-vb
            radRichTextBox.IsSpellCheckingEnabled = False
            ' << radrichtextbox-mef-block_10-vb

            ' >> radrichtextbox-mef-block_11-vb

            radRichTextBox.IsSpellCheckingEnabled = True
            Dim documentSpellChecker As DocumentSpellChecker = TryCast(radRichTextBox.SpellChecker, DocumentSpellChecker)
            documentSpellChecker.AutomaticallyLoadDefaultDictionaries = False
            ' << radrichtextbox-mef-block_11-vb
        End Sub

    End Class
End Namespace
