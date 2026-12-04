using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.TreeView
{
    public class CategoryList
    {
    }

    public partial class PopulatingWithDataDatabindingOverview : Window
    {
        private RadTreeView radTreeView;

        public PopulatingWithDataDatabindingOverview()
        {
            this.InitializeComponent();
        }

        private void SetTreeViewDataContext()
        {
            // >> radtreeview-populating-with-data-databinding-overview-block_2-cs
            radTreeView.DataContext = new CategoryList();
            // << radtreeview-populating-with-data-databinding-overview-block_2-cs
        }

        private void SetLayoutRootDataContext()
        {
            // >> radtreeview-populating-with-data-databinding-overview-block_7-cs
            LayoutRoot.DataContext = new CategoryList();
            // << radtreeview-populating-with-data-databinding-overview-block_7-cs
        }

    }
}