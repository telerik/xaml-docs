Imports Telerik.Windows.Controls
Imports System.Threading
Imports Telerik.Windows.Controls.RichTextBoxUI
Imports Telerik.Windows.Controls.RichTextBoxUI.Dialogs
Imports Telerik.Windows.Documents.FormatProviders.Html
Imports Telerik.Windows.Documents.FormatProviders.OpenXml.Docx
Imports Telerik.Windows.Documents.FormatProviders.Pdf
Imports Telerik.Windows.Documents.FormatProviders.Rtf
Imports Telerik.Windows.Documents.FormatProviders.Txt
Imports Telerik.Windows.Documents.FormatProviders.Xaml
Imports RadEn_USDictionary = Telerik.Windows.Documents.Proofing.RadEn_USDictionary

Namespace WpfApplication.SamplesCS.RichTextBox
    Public Partial Class TroubleshootingCommonProblems
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub ConfigureComposition()
            ' >> radrichtextbox-troubleshooting-common-problems-block_1-vb
            ' format providers

            ' mini toolbars

            ' context menu

            ' the default English spellchecking dictionary

            ' dialogs

            RadCompositionInitializer.Catalog = New TypeCatalog(GetType(XamlFormatProvider), GetType(RtfFormatProvider), GetType(DocxFormatProvider), GetType(PdfFormatProvider), GetType(HtmlFormatProvider), GetType(TxtFormatProvider), GetType(SelectionMiniToolBar), GetType(ImageMiniToolBar), GetType(Telerik.Windows.Controls.RichTextBoxUI.ContextMenu), GetType(Telerik.Windows.Documents.Proofing.RadEn_USDictionary), GetType(AddNewBibliographicSourceDialog), GetType(ChangeEditingPermissionsDialog), GetType(CodeFormattingDialog), GetType(EditCustomDictionaryDialog), GetType(FindReplaceDialog), GetType(FloatingBlockPropertiesDialog), GetType(FontPropertiesDialog), GetType(ImageEditorDialog), GetType(InsertCaptionDialog), GetType(InsertCrossReferenceWindow), GetType(InsertDateTimeDialog), GetType(InsertTableDialog), GetType(InsertTableOfContentsDialog), GetType(ManageBibliographicSourcesDialog), GetType(ManageBookmarksDialog), GetType(ManageStylesDialog), GetType(NotesDialog), GetType(ProtectDocumentDialog), GetType(RadInsertHyperlinkDialog), GetType(RadInsertSymbolDialog), GetType(RadParagraphPropertiesDialog), GetType(SectionColumnsDialog), GetType(SetNumberingValueDialog), GetType(SpellCheckingDialog), GetType(StyleFormattingPropertiesDialog), GetType(TableBordersDialog), GetType(TablePropertiesDialog), GetType(TabStopsPropertiesDialog), GetType(UnprotectDocumentDialog), GetType(WatermarkSettingsDialog))
            ' << radrichtextbox-troubleshooting-common-problems-block_1-vb
        End Sub

        ' >> radrichtextbox-troubleshooting-common-problems-block_2-vb

        ' Thread logic
        Private thread As Thread = New Thread(Sub() Windows.Threading.Dispatcher.CurrentDispatcher.BeginInvokeShutdown(Windows.Threading.DispatcherPriority.Normal))
        ' << radrichtextbox-troubleshooting-common-problems-block_2-vb

    End Class
End Namespace
