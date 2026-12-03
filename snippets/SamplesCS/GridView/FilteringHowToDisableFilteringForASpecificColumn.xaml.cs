using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class FilteringHowToDisableFilteringForASpecificColumn : Window
    {
        public FilteringHowToDisableFilteringForASpecificColumn()
        {
            this.InitializeComponent();
        }

        // >> radgridview-filtering-how-to-disable-filtering-for-a-specific-column-example_2_disable_the_filtering_of_the_name_column_when_generating_it-cs
        private void Grid_AutoGeneratingColumn(object sender, GridViewAutoGeneratingColumnEventArgs e)
        {
            if (e.ItemPropertyInfo.Name == "Name")
            {
                e.Column.IsFilterable = false;
            }
        }
        // << radgridview-filtering-how-to-disable-filtering-for-a-specific-column-example_2_disable_the_filtering_of_the_name_column_when_generating_it-cs
    }
}