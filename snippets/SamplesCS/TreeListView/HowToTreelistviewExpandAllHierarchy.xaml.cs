using System;
using System.Windows;
using Telerik.Windows.Controls;

namespace WpfApplication.SamplesCS.TreeListView
{
    public partial class HowToTreelistviewExpandAllHierarchy : Window
    {
        public HowToTreelistviewExpandAllHierarchy()
        {
            this.InitializeComponent();
            // >> radtreelistview-how-to-treelistview-expand-all-hierarchy-block_1-cs
            treeListView.DataLoaded += new EventHandler<EventArgs>(treeListView_DataLoaded);
            // << radtreelistview-how-to-treelistview-expand-all-hierarchy-block_1-cs
        }

        private RadTreeListView treeListView;



        // >> radtreelistview-how-to-treelistview-expand-all-hierarchy-block_3-cs
        void treeListView_DataLoaded(object sender, EventArgs e)
        {
            treeListView.DataLoaded -= treeListView_DataLoaded;
            treeListView.ExpandAllHierarchyItems();
        }
        // << radtreelistview-how-to-treelistview-expand-all-hierarchy-block_3-cs

    }
}