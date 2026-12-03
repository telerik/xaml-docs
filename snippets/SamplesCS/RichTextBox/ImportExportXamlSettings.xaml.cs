using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Documents.FormatProviders.Xaml;

namespace WpfApplication.SamplesCS.RichTextBox
{
    public partial class ImportExportXamlSettings : Window
    {
        public ImportExportXamlSettings()
        {
            this.InitializeComponent();
        }

        private void ConfigureXamlExport()
        {
            // >> radrichtextbox-import-export-xaml-settings-block_1-cs
            XamlFormatProvider xamlFormatProvider = new XamlFormatProvider();
            XamlExportSettings settings = new XamlExportSettings();
            settings.ImageExportMode = Telerik.Windows.Documents.FormatProviders.Xaml.ImageExportMode.UriSource;
            xamlFormatProvider.ExportSettings = settings;
            // << radrichtextbox-import-export-xaml-settings-block_1-cs
        }

        private void ConfigureXamlPreprocessing()
        {
            // >> radrichtextbox-import-export-xaml-settings-block_2-cs

            XamlFormatProvider provider = new XamlFormatProvider();
            provider.ImportSettings.PreProcessingXaml += (s, args) =>
            {

                args.SkipXamlValidation = true;
            };

            // << radrichtextbox-import-export-xaml-settings-block_2-cs
        }


        // >> radrichtextbox-import-export-xaml-settings-block_3-cs
        private void ConfigureImageImport()
        {
            XamlFormatProvider xamlFormatProvider = new XamlFormatProvider();
            XamlImportSettings settings = new XamlImportSettings();
            xamlFormatProvider.ImportSettings = settings;
            settings.ImageImported += XamlImportSettings_ImageImported;
        }

        private void XamlImportSettings_ImageImported(object sender, ImageImportedEventArgs e)
        {
            var img = e.Image;
        }
        // << radrichtextbox-import-export-xaml-settings-block_3-cs
    }
}