using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class TroubleshootingCannotInsertNewRow : Window
    {
        public TroubleshootingCannotInsertNewRow()
        {
            this.InitializeComponent();
        }

        private string myCustomerID;

        // >> radgridview-troubleshooting-cannot-insert-new-row-solution-cs
        private void ordersGrid_AddingNewDataItem(object sender, Telerik.Windows.Controls.GridView.GridViewAddingNewEventArgs e)
        {
            e.NewObject = new Order() { CustomerID = myCustomerID };
        }
        // << radgridview-troubleshooting-cannot-insert-new-row-solution-cs
    }
}