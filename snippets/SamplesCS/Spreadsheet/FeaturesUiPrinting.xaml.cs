using System.Windows;
using System.Windows.Controls;
using Telerik.Windows.Controls;
using Telerik.Windows.Controls.Spreadsheet;
using Telerik.Documents.Spreadsheet.FormatProviders;

namespace WpfApplication.SamplesCS.Spreadsheet
{
    public partial class FeaturesUiPrinting : Window
    {
        private RadSpreadsheet radSpreadsheet;

        public FeaturesUiPrinting()
        {
            this.InitializeComponent();
            // >> radspreadsheet-features-ui-printing-block_1-cs

            PrintWhatSettings printWhatSettings = new PrintWhatSettings(ExportWhat.ActiveSheet, false);
            this.radSpreadsheet.Print(printWhatSettings);
            // << radspreadsheet-features-ui-printing-block_1-cs

            // >> radspreadsheet-features-ui-printing-block_2-cs

            PrintWhatSettings printWhatSettings1 = new PrintWhatSettings(ExportWhat.ActiveSheet, false);

            // Prints showing the print dialog.
            this.radSpreadsheet.Print(printWhatSettings1);

            // Prints silently to the default printer without showing the print dialog.
            this.radSpreadsheet.Print(printWhatSettings1, new PrintDialog());

            // << radspreadsheet-features-ui-printing-block_2-cs
        }



    }
}