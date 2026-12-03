using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.Spreadsheet
{
    public partial class FeaturesUiDataValidation : Window
    {
        private bool showCircles;
        private RadSpreadsheet radSpreadsheet;

        public FeaturesUiDataValidation()
        {
            this.InitializeComponent();
            // >> radspreadsheet-features-ui-data-validation-block_1-cs
            if (showCircles)
            {
                this.radSpreadsheet.ActiveWorksheetEditor.CircleInvalidData();
            }
            else
            {
                this.radSpreadsheet.ActiveWorksheetEditor.ClearInvalidDataCircles();
            }
            // << radspreadsheet-features-ui-data-validation-block_1-cs
        }



    }
}