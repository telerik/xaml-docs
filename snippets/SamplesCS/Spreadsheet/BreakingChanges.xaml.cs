using System.Windows;
using Telerik.Windows.Controls;
using Telerik.Documents.Spreadsheet.Model;
using Telerik.Documents.Model;

namespace WpfApplication.SamplesCS.Spreadsheet
{
    public partial class BreakingChanges : Window
    {
        private Workbook workbook;

        public BreakingChanges()
        {
            this.InitializeComponent();
            // >> radspreadsheet-breaking-changes-block_1-cs
            foreach (Worksheet worksheet in workbook.Worksheets)
            {
                worksheet.WorksheetPageSetup.PaperType = PaperTypes.A4;
            }
            // << radspreadsheet-breaking-changes-block_1-cs
        }



    }
}