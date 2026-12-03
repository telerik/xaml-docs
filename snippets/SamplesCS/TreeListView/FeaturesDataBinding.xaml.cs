using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.TreeListView
{
    public class WarehouseService
    {
        public static System.Collections.ObjectModel.ObservableCollection<object> GetWarehouseData()
        {
            return new System.Collections.ObjectModel.ObservableCollection<object>();
        }

        public static System.Collections.IEnumerable GetNames()
        {
            return new string[0];
        }
    }

    public partial class FeaturesDataBinding : Window
    {
        public FeaturesDataBinding()
        {
            this.InitializeComponent();
        }

        private void Block1Wrapper()
        {
            // >> radtreelistview-features-data-binding-block_1-cs

            this.radTreeListView.ItemsSource = WarehouseService.GetWarehouseData();
            // << radtreelistview-features-data-binding-block_1-cs
        }

    }
}