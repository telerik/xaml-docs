using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class FilteringHowToHowtoRemoveSomeOfTheAvailableFilterOperators : Window
    {
        public FilteringHowToHowtoRemoveSomeOfTheAvailableFilterOperators()
        {
            this.InitializeComponent();
        }

        // >> radgridview-filtering-how-to-howto-remove-some-of-the-available-filter-operators-block_1-cs
        private void OnRadGridViewFilterOperatorsLoading(object sender, Telerik.Windows.Controls.GridView.FilterOperatorsLoadingEventArgs e)
        {
            if (e.Column.UniqueName == "HireDate")
            {
                e.AvailableOperators.Remove(Telerik.Windows.Data.FilterOperator.IsEqualTo);
                e.AvailableOperators.Remove(Telerik.Windows.Data.FilterOperator.IsNotEqualTo);

                e.AvailableOperators.Remove(Telerik.Windows.Data.FilterOperator.IsGreaterThanOrEqualTo);
                e.AvailableOperators.Remove(Telerik.Windows.Data.FilterOperator.IsLessThanOrEqualTo);

                e.AvailableOperators.Remove(Telerik.Windows.Data.FilterOperator.IsNull);
                e.AvailableOperators.Remove(Telerik.Windows.Data.FilterOperator.IsNotNull);

                e.DefaultOperator1 = Telerik.Windows.Data.FilterOperator.IsGreaterThan;
                e.DefaultOperator2 = Telerik.Windows.Data.FilterOperator.IsLessThan;
            }
        }
        // << radgridview-filtering-how-to-howto-remove-some-of-the-available-filter-operators-block_1-cs
    }
}