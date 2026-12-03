Imports System.Windows
Imports Telerik.Windows.Documents.FormatProviders
Imports Telerik.Windows.Documents.FormatProviders.Html
Imports Telerik.Windows.Documents.FormatProviders.OpenXml.Docx
Imports Telerik.Windows.Documents.Model

Namespace WpfApplication.SamplesCS.RichTextBox
    Public Partial Class ImportExportFeaturesImportExportFormatprovidersmanager
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Class CustomHtmlFormatProvider
            Inherits HtmlFormatProvider
        End Class

        Private Sub RegisterCustomProvider()
            ' >> radrichtextbox-import-export-features-import-export-formatprovidersmanager-block_2-vb

            Call DocumentFormatProvidersManager.RegisterFormatProvider(New CustomHtmlFormatProvider())
            ' << radrichtextbox-import-export-features-import-export-formatprovidersmanager-block_2-vb
        End Sub

        Private Sub ConfigureDocxProvider()
            ' >> radrichtextbox-import-export-features-import-export-formatprovidersmanager-block_4-vb

            Dim docxFormatProvider As DocxFormatProvider = TryCast(DocumentFormatProvidersManager.GetProviderByExtension("docx"), DocxFormatProvider)
            docxFormatProvider.ExportSettings.FieldResultMode = FieldDisplayMode.Code
            ' << radrichtextbox-import-export-features-import-export-formatprovidersmanager-block_4-vb
        End Sub

    End Class
End Namespace
