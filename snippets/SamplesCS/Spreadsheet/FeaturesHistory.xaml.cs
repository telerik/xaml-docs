using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.Spreadsheet
{
    public partial class FeaturesHistory : Window
    {
        public FeaturesHistory()
        {
            this.InitializeComponent();
        }

        // >> radspreadsheet-features-history-block_2-cs
        private void OnUndoButtonClicked(object sender, RoutedEventArgs e)
        {
            this.radSpreadsheet.Workbook.History.Undo();
        }

        private void OnRedoButtonClicked(object sender, RoutedEventArgs e)
        {
            this.radSpreadsheet.Workbook.History.Redo();
        }
        // << radspreadsheet-features-history-block_2-cs

    }
}