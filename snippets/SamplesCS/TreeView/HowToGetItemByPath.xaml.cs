using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.TreeView
{
    public partial class HowToGetItemByPath : Window
    {
        RadTreeView radTreeView;
        public HowToGetItemByPath()
        {
            this.InitializeComponent();
        }

        // >> radtreeview-how-to-get-item-by-path-block_3-cs
        private void GetTreeViewItemByPath()
        {
            string path = "Sport Categories|Football|Soccer";
            RadTreeViewItem targetItem = radTreeView.GetItemByPath(path, "|");
        }
        // << radtreeview-how-to-get-item-by-path-block_3-cs

        // >> radtreeview-how-to-get-item-by-path-block_5-cs
        void AddEventHandler()
        {
            this.radTreeView.Loaded += new RoutedEventHandler(radTreeView_Loaded);
        }
        private void radTreeView_Loaded(object sender, RoutedEventArgs e)
        {
            // If the treeview is data bound, use the
            // GetItemByPath method here - when the treeview has already loaded.
        }
        // << radtreeview-how-to-get-item-by-path-block_5-cs

        // >> radtreeview-how-to-get-item-by-path-block_7-cs
        private void GetTreeViewItemByPath2()
        {
            string path = "Sport Categories|Football|Soccer";
            radTreeView.PathSeparator = "|";
            RadTreeViewItem targetItem = radTreeView.GetItemByPath(path);
        }
        // << radtreeview-how-to-get-item-by-path-block_7-cs

    }
}