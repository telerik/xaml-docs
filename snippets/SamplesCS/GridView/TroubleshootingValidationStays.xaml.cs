using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Controls.GridView;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class TroubleshootingValidationStays : Window
    {
        public TroubleshootingValidationStays()
        {
            this.InitializeComponent();
        }

        // >> radgridview-troubleshooting-validation-stays-example_1_clearing_user_defined_errors-cs
        private void rgvTest_RowEditEnded(object sender, GridViewRowEditEndedEventArgs e)
        {
            if (e.EditAction == GridViewEditAction.Cancel)
            {
                e.UserDefinedErrors.Clear();
            }
        }
        // << radgridview-troubleshooting-validation-stays-example_1_clearing_user_defined_errors-cs
    }
}