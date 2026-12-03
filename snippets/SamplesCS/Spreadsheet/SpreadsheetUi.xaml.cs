using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.Spreadsheet
{
    public partial class SpreadsheetUi : Window
    {
        public SpreadsheetUi()
        {
            this.InitializeComponent();
            // >> radspreadsheet-spreadsheet-ui-block_5-cs
            this.radSpreadsheet.WorksheetEditorContextMenu = null;
            // << radspreadsheet-spreadsheet-ui-block_5-cs
        }
    }
}