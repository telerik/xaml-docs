using System.Windows;
using Telerik.Windows.Controls;
using Telerik.Documents.Spreadsheet.Model;

namespace WpfApplication.SamplesCS.Spreadsheet
{
    public partial class HowtoUiRestrictingNumberOfVisibleRowsAndColumns : Window
    {
        private RadSpreadsheet radSpreadsheet;

        public HowtoUiRestrictingNumberOfVisibleRowsAndColumns()
        {
            this.InitializeComponent();
            // >> radspreadsheet-howto-ui-restricting-number-of-visible-rows-and-columns-block_1-cs
            radSpreadsheet.VisibleSize = new SizeI(50, 100);
            // << radspreadsheet-howto-ui-restricting-number-of-visible-rows-and-columns-block_1-cs
        }



    }
}