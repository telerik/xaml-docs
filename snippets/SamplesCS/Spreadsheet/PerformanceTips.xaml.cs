using Telerik.Windows.Controls;
using System.Windows;
using System.Linq;

namespace WpfApplication.SamplesCS.Spreadsheet
{
    public partial class PerformanceTips : Window
    {
        private FrameworkElement spreadsheetRibbon;

        public PerformanceTips()
        {
            this.InitializeComponent();
            // >> radspreadsheet-performance-tips-block_1-cs
            this.spreadsheetRibbon.ChildrenOfType<RadRibbonView>().FirstOrDefault().Items.RemoveAt(0);
            // << radspreadsheet-performance-tips-block_1-cs
        }



    }
}