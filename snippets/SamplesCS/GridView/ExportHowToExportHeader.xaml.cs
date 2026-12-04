using Telerik.Windows.Controls;
using System.Windows;
using System.Windows.Controls;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class ExportHowToExportHeader : Window
    {
        public ExportHowToExportHeader()
        {
            this.InitializeComponent();
        }

        // >> radgridview-export-how-to-export-header-example_2_handle_the_elementexporting_event-cs
        private void clubsGrid_ElementExporting(object sender, GridViewElementExportingEventArgs e)
        {
            if (e.Value != null && e.Value.GetType() == typeof(TextBlock))
                e.Value = (e.Value as TextBlock).Text;
        }
        // << radgridview-export-how-to-export-header-example_2_handle_the_elementexporting_event-cs
    }
}