using Telerik.Windows.Controls;
using System.Windows;
using System.Linq;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class FilteringHowToHowtoDisplayAllDistinctValues : Window
    {
        public FilteringHowToHowtoDisplayAllDistinctValues()
        {
            this.InitializeComponent();
        }

        // >> radgridview-filtering-how-to-howto-display-all-distinct-values-block_1-cs
        private void OnRadGridViewDistinctValuesLoading(object sender, Telerik.Windows.Controls.GridView.GridViewDistinctValuesLoadingEventArgs e)
        {
            e.ItemsSource = ((Telerik.Windows.Controls.RadGridView)sender).GetDistinctValues(e.Column, false);
        }
        // << radgridview-filtering-how-to-howto-display-all-distinct-values-block_1-cs

        // >> radgridview-filtering-how-to-howto-display-all-distinct-values-block_2-cs
        private void OnRadGridViewDistinctValuesLoading2(object sender, Telerik.Windows.Controls.GridView.GridViewDistinctValuesLoadingEventArgs e)
        {
            e.ItemsSource = ((Telerik.Windows.Controls.RadGridView)sender).GetDistinctValues(e.Column, true, 15);
        }
        // << radgridview-filtering-how-to-howto-display-all-distinct-values-block_2-cs

        // >> radgridview-filtering-how-to-howto-display-all-distinct-values-block_3-cs
        private void OnRadGridViewFiltered(object sender, Telerik.Windows.Controls.GridView.GridViewFilteredEventArgs e)
        {
            foreach (var item in e.ColumnFilterDescriptor.DistinctFilter.FilterDescriptors)
            {
                item.IsCaseSensitive = false;
            }
        }

        private void OnRadGridViewDistinctValuesLoading3(object sender, Telerik.Windows.Controls.GridView.GridViewDistinctValuesLoadingEventArgs e)
        {
            e.ItemsSource = ((Telerik.Windows.Controls.RadGridView)sender).GetDistinctValues(e.Column, false).OfType<string>().Select(x => x.ToLower()).Distinct();
        }
        // << radgridview-filtering-how-to-howto-display-all-distinct-values-block_3-cs
    }
}