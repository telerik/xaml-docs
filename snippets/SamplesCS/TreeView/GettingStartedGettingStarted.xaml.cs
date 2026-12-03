using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.TreeView
{
    public partial class GettingStartedGettingStarted : Window
    {
        public GettingStartedGettingStarted()
        {
            this.InitializeComponent();
        }

        private void CreateTreeView()
        {
            // >> radtreeview-getting-started-getting-started-block_3-cs
            RadTreeView treeView = new RadTreeView();
            treeView.Items.Add(new RadTreeViewItem() { Header = "Football" });
            treeView.Items.Add(new RadTreeViewItem() { Header = "Tennis" });
            treeView.Items.Add(new RadTreeViewItem() { Header = "Cycling" });
            treeView.Items.Add(new RadTreeViewItem() { Header = "Basketball" });
            // << radtreeview-getting-started-getting-started-block_3-cs
        }

    }
}