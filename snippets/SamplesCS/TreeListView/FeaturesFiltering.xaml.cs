using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Controls.GridView;

namespace WpfApplication.SamplesCS.TreeListView
{
    public partial class FeaturesFiltering : Window
    {
        public FeaturesFiltering()
        {
            this.InitializeComponent();
        }

        // >> radtreelistview-features-filtering-block_1-cs

        private void radTreeListView_DistinctValuesLoading(object sender, GridViewDistinctValuesLoadingEventArgs e)
        {
            e.ItemsSource = WarehouseService.GetNames();
        }
        // << radtreelistview-features-filtering-block_1-cs

    }
}