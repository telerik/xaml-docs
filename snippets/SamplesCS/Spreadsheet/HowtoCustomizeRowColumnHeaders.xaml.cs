using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Documents.Spreadsheet.Utilities;

namespace WpfApplication.SamplesCS.Spreadsheet
{
    public partial class HowtoCustomizeRowColumnHeaders : Window
    {
        private RadSpreadsheet radSpreadsheet;

        public HowtoCustomizeRowColumnHeaders()
        {
            this.InitializeComponent();
        }

        // >> radspreadsheet-howto-customize-row-column-headers-block_1-cs
        public class CustomNameConverter : HeaderNameRenderingConverterBase
        {
            protected override string ConvertColumnIndexToNameOverride(HeaderNameRenderingConverterContext context, int columnIndex)
            {
                if (columnIndex == 0 &&
                    context.VisibleRange.FromIndex.RowIndex >= 1 && context.VisibleRange.FromIndex.RowIndex <= 5)
                {
                    return "First Name";
                }

                return base.ConvertColumnIndexToNameOverride(context, columnIndex);
            }
        }
        // << radspreadsheet-howto-customize-row-column-headers-block_1-cs

        private void Block2Method()
        {
            // >> radspreadsheet-howto-customize-row-column-headers-block_2-cs
            this.radSpreadsheet.Workbook.Worksheets[0].HeaderNameRenderingConverter = new CustomNameConverter();
            // << radspreadsheet-howto-customize-row-column-headers-block_2-cs
        }
    }
}