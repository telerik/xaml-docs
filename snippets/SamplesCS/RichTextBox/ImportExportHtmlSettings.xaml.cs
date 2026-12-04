using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Documents.FormatProviders.Html;

namespace WpfApplication.SamplesCS.RichTextBox
{
    public partial class ImportExportHtmlSettings : Window
    {
        public ImportExportHtmlSettings()
        {
            this.InitializeComponent();
        }

        private void IgnoreHtmlProperties()
        {
            // >> radrichtextbox-import-export-html-settings-block_1-cs

            HtmlExportSettings htmlExportSettings = new HtmlExportSettings();
            htmlExportSettings.PropertiesToIgnore["span"].Add("color");
            htmlExportSettings.PropertiesToIgnore["span"].Add("text-decoration");
            htmlExportSettings.PropertiesToIgnore["span"].Add("font-weight");
            htmlExportSettings.PropertiesToIgnore["span"].Add("font-style");
            htmlExportSettings.PropertiesToIgnore["span"].Add("font-family");
            htmlExportSettings.PropertiesToIgnore["span"].Add("font-size");
            htmlExportSettings.PropertiesToIgnore["span"].Add("dir");

            htmlExportSettings.PropertiesToIgnore["p"].Add("margin-top");
            htmlExportSettings.PropertiesToIgnore["p"].Add("margin-bottom");
            htmlExportSettings.PropertiesToIgnore["p"].Add("margin-left");
            htmlExportSettings.PropertiesToIgnore["p"].Add("margin-right");
            htmlExportSettings.PropertiesToIgnore["p"].Add("line-height");
            htmlExportSettings.PropertiesToIgnore["p"].Add("text-indent");
            htmlExportSettings.PropertiesToIgnore["p"].Add("text-align");
            htmlExportSettings.PropertiesToIgnore["p"].Add("direction");

            htmlExportSettings.PropertiesToIgnore["table"].Add("border-top");
            htmlExportSettings.PropertiesToIgnore["table"].Add("border-bottom");
            htmlExportSettings.PropertiesToIgnore["table"].Add("border-left");
            htmlExportSettings.PropertiesToIgnore["table"].Add("border-right");
            htmlExportSettings.PropertiesToIgnore["table"].Add("table-layout");
            htmlExportSettings.PropertiesToIgnore["table"].Add("margin-left");
            htmlExportSettings.PropertiesToIgnore["table"].Add("border-spacing");

            htmlExportSettings.PropertiesToIgnore["td"].Add("border-top");
            htmlExportSettings.PropertiesToIgnore["td"].Add("border-bottom");
            htmlExportSettings.PropertiesToIgnore["td"].Add("border-left");
            htmlExportSettings.PropertiesToIgnore["td"].Add("border-right");
            htmlExportSettings.PropertiesToIgnore["td"].Add("padding");
            htmlExportSettings.PropertiesToIgnore["td"].Add("vertical-align");
            // << radrichtextbox-import-export-html-settings-block_1-cs
        }

        private void ConfigureHtmlExport()
        {
            // >> radrichtextbox-import-export-html-settings-block_2-cs
            HtmlExportSettings htmlExportSettings = new HtmlExportSettings();
            htmlExportSettings.ExportBoldAsStrong = true;
            htmlExportSettings.SpanExportMode = SpanExportMode.AlwaysExport;

            HtmlFormatProvider htmlFormatProvider = new HtmlFormatProvider();
            htmlFormatProvider.ExportSettings = htmlExportSettings;
            // << radrichtextbox-import-export-html-settings-block_2-cs
        }

        private void ConfigureHtmlImport()
        {
            // >> radrichtextbox-import-export-html-settings-block_3-cs
            HtmlImportSettings htmlImportSettings = new HtmlImportSettings();
            htmlImportSettings.UseDefaultStylesheetForFontProperties = true;

            HtmlFormatProvider htmlFormatProvider = new HtmlFormatProvider();
            htmlFormatProvider.ImportSettings = htmlImportSettings;
            // << radrichtextbox-import-export-html-settings-block_3-cs
        }

    }
}