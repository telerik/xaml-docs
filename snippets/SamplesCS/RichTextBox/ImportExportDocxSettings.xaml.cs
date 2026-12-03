using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Documents.FormatProviders;
using Telerik.Windows.Documents.FormatProviders.OpenXml.Docx;
using Telerik.Windows.Documents.Model;

namespace WpfApplication.SamplesCS.RichTextBox
{
    public partial class ImportExportDocxSettings : Window
    {
        public ImportExportDocxSettings()
        {
            this.InitializeComponent();
        }

        // >> radrichtextbox-import-export-docx-settings-block_1-cs
        public void SetupDefaultDocxFormatProvider()
        {
            //Obtain a reference to the format provider used by the default UI - RadRichTextBoxRibbonUI
            DocxFormatProvider docxFormatProvider = DocumentFormatProvidersManager.GetProviderByExtension("docx") as DocxFormatProvider;

            DocxExportSettings docxExportSettings = new DocxExportSettings();
            docxExportSettings.FieldResultMode = FieldDisplayMode.DisplayName;

            docxFormatProvider.ExportSettings = docxExportSettings;
        }
        // << radrichtextbox-import-export-docx-settings-block_1-cs

    }
}