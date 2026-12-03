Imports System.Windows
Imports Telerik.Windows.Documents.FormatProviders
Imports Telerik.Windows.Documents.FormatProviders.OpenXml.Docx
Imports Telerik.Windows.Documents.Model

Namespace WpfApplication.SamplesCS.RichTextBox
    Public Partial Class ImportExportDocxSettings
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radrichtextbox-import-export-docx-settings-block_1-vb
        Public Sub SetupDefaultDocxFormatProvider()
            'Obtain a reference to the format provider used by the default UI - RadRichTextBoxRibbonUI
            Dim docxFormatProvider As DocxFormatProvider = TryCast(DocumentFormatProvidersManager.GetProviderByExtension("docx"), DocxFormatProvider)

            Dim docxExportSettings As DocxExportSettings = New DocxExportSettings()
            docxExportSettings.FieldResultMode = FieldDisplayMode.DisplayName

            docxFormatProvider.ExportSettings = docxExportSettings
        End Sub
        ' << radrichtextbox-import-export-docx-settings-block_1-vb

    End Class
End Namespace
