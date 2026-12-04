using Telerik.Windows.Controls;
using System.Windows;
using System.Windows.Media;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class ExportHowToStyleExportedHtmlDocuments : Window
    {
        public ExportHowToStyleExportedHtmlDocuments()
        {
            this.InitializeComponent();
        }

        // >> radgridview-export-how-to-style-exported-html-documents-example_1_set_the_properties_of_the_visualparameters-cs
        private void clubsGrid_ElementExporting_1(object sender, GridViewElementExportingEventArgs e)
        {
            if (e.VisualParameters is GridViewHtmlVisualExportParameters)
            {
                var param = e.VisualParameters as GridViewHtmlVisualExportParameters;
                param.Background = Colors.Red;
                param.FontFamily = new FontFamily("Verdana");
                param.FontSize = 30;
                param.FontWeight = FontWeights.Bold;
                param.Foreground = Colors.Green;
                param.Height = 50;
                param.TextAlignment = TextAlignment.Center;
                param.VerticalAlignment = VerticalAlignment.Bottom;
                param.Width = 500;
            }
        }
        // << radgridview-export-how-to-style-exported-html-documents-example_1_set_the_properties_of_the_visualparameters-cs
    }
}