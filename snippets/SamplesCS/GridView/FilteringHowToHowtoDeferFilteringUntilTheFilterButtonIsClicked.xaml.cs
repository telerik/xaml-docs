using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class FilteringHowToHowtoDeferFilteringUntilTheFilterButtonIsClicked : Window
    {
        private RadGridView GridView;

        public FilteringHowToHowtoDeferFilteringUntilTheFilterButtonIsClicked()
        {
            this.InitializeComponent();
        }

        // >> radgridview-filtering-how-to-howto-defer-filtering-until-the-filter-button-is-clicked-example_1_set_the_isfilteringdeferred_on_all_columns-cs
        private void GridView_Loaded(object sender, RoutedEventArgs e)
        {
            foreach (var column in this.GridView.Columns)
            {
                column.IsFilteringDeferred = true;
            }
        }
        // << radgridview-filtering-how-to-howto-defer-filtering-until-the-filter-button-is-clicked-example_1_set_the_isfilteringdeferred_on_all_columns-cs
    }
}