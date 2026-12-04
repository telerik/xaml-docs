using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.Spreadsheet
{
    public partial class HowtoHideRowColumnHeadersAndGridlines : Window
    {
        private RadSpreadsheet radSpreadsheet;

        public HowtoHideRowColumnHeadersAndGridlines()
        {
            this.InitializeComponent();

            // >> radspreadsheet-howto-hide-row-column-headers-and-gridlines-block_1-cs
            this.radSpreadsheet.ActiveWorksheetEditor.ShowRowColumnHeadings = false;
            // << radspreadsheet-howto-hide-row-column-headers-and-gridlines-block_1-cs

            // >> radspreadsheet-howto-hide-row-column-headers-and-gridlines-block_2-cs
            this.radSpreadsheet.ActiveWorksheetEditor.ShowGridlines = false;
            // << radspreadsheet-howto-hide-row-column-headers-and-gridlines-block_2-cs
        }


    }
}