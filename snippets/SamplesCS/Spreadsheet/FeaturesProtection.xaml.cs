using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Documents.Spreadsheet.Model.Protection;

namespace WpfApplication.SamplesCS.Spreadsheet
{
    public partial class FeaturesProtection : Window
    {
        public FeaturesProtection()
        {
            this.InitializeComponent();
        }

        // >> radspreadsheet-features-protection-block_2-cs
        private void OnProtectButtonClicked(object sender, RoutedEventArgs e)
        {
            this.radSpreadsheet.ActiveWorksheet.Protect("Telerik", WorksheetProtectionOptions.Default);
        }

        private void OnUnprotectButtonClicked(object sender, RoutedEventArgs e)
        {
            this.radSpreadsheet.ActiveWorksheet.Unprotect("Telerik");
        }
        // << radspreadsheet-features-protection-block_2-cs

    }
}