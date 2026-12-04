using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Controls.Spreadsheet.Worksheets;

namespace WpfApplication.SamplesCS.Spreadsheet
{
    public partial class FeaturesCopyAndPaste : Window
    {
        public FeaturesCopyAndPaste()
        {
            this.InitializeComponent();
        }

        // >> radspreadsheet-features-copy-and-paste-block_2-cs
        private void OnCopyCellsButtonClicked(object sender, RoutedEventArgs e)
        {
            Selection selection = this.spreadsheet.ActiveWorksheetEditor.Selection;

            this.spreadsheet.CommandDescriptors.Copy.Command.Execute(selection);
        }

        private void OnPasteCellsButtonClicked(object sender, RoutedEventArgs e)
        {
            this.spreadsheet.ActiveWorksheetEditor.Paste();
        }
        // << radspreadsheet-features-copy-and-paste-block_2-cs

    }
}