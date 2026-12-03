using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class FilteringHowToHowtoChangeTheDefaultSelectedFilterOperator : Window
    {
        public FilteringHowToHowtoChangeTheDefaultSelectedFilterOperator()
        {
            this.InitializeComponent();
        }

        // >> radgridview-filtering-how-to-howto-change-the-default-selected-filter-operator-block_1-cs
        private void OnRadGridViewFilterOperatorsLoading(object sender, Telerik.Windows.Controls.GridView.FilterOperatorsLoadingEventArgs e)
        {
            if (e.Column.UniqueName == "HireDate")
            {
                e.DefaultOperator1 = Telerik.Windows.Data.FilterOperator.IsGreaterThan;
                e.DefaultOperator2 = Telerik.Windows.Data.FilterOperator.IsLessThan;
            }
        }
        // << radgridview-filtering-how-to-howto-change-the-default-selected-filter-operator-block_1-cs
    }
}