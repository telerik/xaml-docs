using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class FilteringHowToHowtoHideTheFilterButton : Window
    {
        public FilteringHowToHowtoHideTheFilterButton()
        {
            this.InitializeComponent();
        }

        // >> radgridview-filtering-how-to-howto-hide-the-filter-button-example_2_hide_filter_button_in_code_behind-cs

        private void Grid_AutoGeneratingColumn(object sender, GridViewAutoGeneratingColumnEventArgs e)
        {
            if (e.ItemPropertyInfo.PropertyType == typeof(string))
            {
                e.Column.IsFilteringDeferred = false;
                e.Column.ShowFilterButton = false;
            }
        }
        // << radgridview-filtering-how-to-howto-hide-the-filter-button-example_2_hide_filter_button_in_code_behind-cs
    }
}