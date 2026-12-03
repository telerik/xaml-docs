using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.Spreadsheet
{
    public partial class HowtoZoomInOrOutAWorksheet : Window
    {
        private RadSpreadsheet radSpreadsheet;

        public HowtoZoomInOrOutAWorksheet()
        {
            this.InitializeComponent();
            // >> radspreadsheet-howto-zoom-in-or-out-a-worksheet-block_1-cs

            this.radSpreadsheet.ActiveWorksheetEditor.ScaleFactor = new Size(2, 2);
            // << radspreadsheet-howto-zoom-in-or-out-a-worksheet-block_1-cs

            // >> radspreadsheet-howto-zoom-in-or-out-a-worksheet-block_2-cs

            this.radSpreadsheet.ActiveWorksheetEditor.ScaleFactor = new Size(0.5, 0.5);
            // << radspreadsheet-howto-zoom-in-or-out-a-worksheet-block_2-cs
        }



    }
}