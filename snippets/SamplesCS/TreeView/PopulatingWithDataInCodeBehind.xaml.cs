using Telerik.Windows.Controls;
using System.Windows;
using System.Windows.Media;

namespace WpfApplication.SamplesCS.TreeView
{
    public partial class PopulatingWithDataInCodeBehind : Window
    {
        public PopulatingWithDataInCodeBehind()
        {
            this.InitializeComponent();
        }

        // >> radtreeview-populating-with-data-in-code-behind-block_2-cs
        private void AddTreeViewItems()
        {
            RadTreeViewItem category = new RadTreeViewItem();
            category.Header = "Category1";
            category.Foreground = new SolidColorBrush(Colors.Green);
            radTreeView.Items.Add(category);
            category = new RadTreeViewItem();
            category.Header = "Category2";
            category.Foreground = new SolidColorBrush(Colors.Purple);
            radTreeView.Items.Add(category);
        }
        // << radtreeview-populating-with-data-in-code-behind-block_2-cs

        // >> radtreeview-populating-with-data-in-code-behind-block_6-cs
        private void RemoveTreeViewItem(RadTreeViewItem itemToRemove)
        {
            radTreeView.Items.Remove(itemToRemove);
        }
        // << radtreeview-populating-with-data-in-code-behind-block_6-cs

    }
}

namespace WpfApplication.SamplesCS.TreeView.PopulatingWithDataInCodeBehindBlock4
{
    using Telerik.Windows.Controls;
    using System.Windows.Media;

    public class Block4Scaffold
    {
        private RadTreeView radTreeView;

        // >> radtreeview-populating-with-data-in-code-behind-block_4-cs
        private void AddTreeViewItems()
        {
            RadTreeViewItem category = new RadTreeViewItem();
            category.Header = "Category1";
            category.Foreground = new SolidColorBrush(Colors.Green);
            radTreeView.Items.Add(category);

            // Adding child items
            RadTreeViewItem product = new RadTreeViewItem();
            product.Header = "Product1.1";
            category.Items.Add(product);
            product = new RadTreeViewItem();
            product.Header = "Product1.1";
            category.Items.Add(product);

            category = new RadTreeViewItem();
            category.Header = "Category2";
            category.Foreground = new SolidColorBrush(Colors.Purple);
            radTreeView.Items.Add(category);

            // Adding child items
            product = new RadTreeViewItem();
            product.Header = "Product2.1";
            category.Items.Add(product);
            product = new RadTreeViewItem();
            product.Header = "Product2.2";
            category.Items.Add(product);
        }
        // << radtreeview-populating-with-data-in-code-behind-block_4-cs
    }
}