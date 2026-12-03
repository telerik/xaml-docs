using Telerik.Windows.Controls;
using System.Windows;
using System.Windows.Media;
using Telerik.Windows.Documents.FormatProviders;
using Telerik.Windows.Documents.FormatProviders.Rtf;
using Telerik.Windows.Documents.Model;

namespace WpfApplication.SamplesCS.RichTextBox
{
    public partial class ImportExportRtfSettings : Window
    {
        public ImportExportRtfSettings()
        {
            this.InitializeComponent();
        }

        private void ConfigureRtfExport()
        {
        // >> radrichtextbox-import-export-rtf-settings-block_1-cs
        RtfExportSettings exportSettings = new RtfExportSettings();
        exportSettings.ExportImagesInCompatibilityMode = true;
		exportSettings.FieldResultMode = FieldDisplayMode.DisplayName;
		
		RtfFormatProvider rtfFormatProvider = new RtfFormatProvider();
        rtfFormatProvider.ExportSettings = exportSettings;
// << radrichtextbox-import-export-rtf-settings-block_1-cs
        }

        private void ConfigureRtfImport()
        {
// >> radrichtextbox-import-export-rtf-settings-block_2-cs
	RtfFormatProvider rtfFormatProvider = DocumentFormatProvidersManager.GetProviderByExtension("rtf") as RtfFormatProvider;
        RtfImportSettings rtfImportSettings = new RtfImportSettings();
        rtfImportSettings.FontSubstituting += rtfImportSettings_FontSubstituting;
	rtfFormatProvider.ImportSettings = rtfImportSettings;

	void rtfImportSettings_FontSubstituting(object sender, FontSubstitutingEventArgs e)
        {
            if (e.OriginalFontName.Equals("Cambria"))
            {
                e.SubstitutionFontFamily = new FontFamily("Calibri");
            }
        }
        // << radrichtextbox-import-export-rtf-settings-block_2-cs
        }

    }
}