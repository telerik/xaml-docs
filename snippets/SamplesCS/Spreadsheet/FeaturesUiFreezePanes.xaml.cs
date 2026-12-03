using System.Windows;
using Telerik.Windows.Controls;
using Telerik.Windows.Controls.Spreadsheet.Worksheets;
using Telerik.Documents.Spreadsheet.Model;

namespace WpfApplication.SamplesCS.Spreadsheet
{
    public partial class FeaturesUiFreezePanes : Window
    {
        private RadSpreadsheet radSpreadsheet;

        public FeaturesUiFreezePanes()
        {
            this.InitializeComponent();
            // >> radspreadsheet-features-ui-freeze-panes-block_1-cs
            RadWorksheetEditor worksheetEditor = radSpreadsheet.ActiveWorksheetEditor;
            worksheetEditor.FreezePanes(new CellIndex(4, 1));
            // << radspreadsheet-features-ui-freeze-panes-block_1-cs

            // >> radspreadsheet-features-ui-freeze-panes-block_2-cs
            RadWorksheetEditor worksheetEditor1 = radSpreadsheet.ActiveWorksheetEditor;
            worksheetEditor.UnfreezePanes();
            // << radspreadsheet-features-ui-freeze-panes-block_2-cs
        }



    }
}