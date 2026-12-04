using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Documents.Spreadsheet.Model;

namespace WpfApplication.SamplesCS.Spreadsheet
{
    public partial class FeaturesFindAndReplace : Window
    {
        public FeaturesFindAndReplace()
        {
            this.InitializeComponent();
        }

        // >> radspreadsheet-features-find-and-replace-block_2-cs
        private void OnReplaceButtonClicked(object sender, RoutedEventArgs e)
        {
            Worksheet activeWorksheet = this.spreadsheet.ActiveWorksheet;

            ReplaceOptions options = new ReplaceOptions()
            {
                StartCell = new WorksheetCellIndex(activeWorksheet, 0, 0),
                FindBy = FindBy.Rows,
                FindWhat = this.replaceWhatWatermarkTextBox.Text.ToString(),
                ReplaceWith = this.replaceWithWatermarkTextBox.Text.ToString(),
                FindWithin = FindWithin.Sheet,
            };

            if (activeWorksheet.ReplaceAll(options) > 0)
            {
                RadWindow.Alert("Replace was successful!");
            }
        }
        // << radspreadsheet-features-find-and-replace-block_2-cs

    }
}