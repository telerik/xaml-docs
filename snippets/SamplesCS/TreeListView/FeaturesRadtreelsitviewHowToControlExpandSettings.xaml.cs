using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.TreeListView
{
    public partial class FeaturesRadtreelsitviewHowToControlExpandSettings : Window
    {
        public FeaturesRadtreelsitviewHowToControlExpandSettings()
        {
            this.InitializeComponent();
        }

        private RadTreeListView TreeListView;

        // >> radtreelistview-features-radtreelsitview-how-to-control-expand-settings-block_1-cs
        private void TreeListView_Loaded(object sender, RoutedEventArgs e)
        {
            TreeListView.ExpandHierarchyItem(TreeListView.Items[2], true);
        }
        // << radtreelistview-features-radtreelsitview-how-to-control-expand-settings-block_1-cs

        // >> radtreelistview-features-radtreelsitview-how-to-control-expand-settings-block_2-cs
        public class WarehouseItem : ViewModelBase
        {
            // other members

            private bool isExpanded;

            public bool IsExpanded
            {
                get
                {
                    return this.isExpanded;
                }
                set
                {
                    if (value != this.isExpanded)
                    {
                        this.isExpanded = value;
                        this.OnPropertyChanged("IsExpanded");
                    }
                }
            }
        }
        // << radtreelistview-features-radtreelsitview-how-to-control-expand-settings-block_2-cs

    }
}