using System.Windows;
using Telerik.Pivot.Core;
using Telerik.Windows.Controls;

namespace WpfApplication.SamplesCS.PivotGrid
{
    public partial class FeaturesExpandBehavior : Window
    {
        public FeaturesExpandBehavior()
        {
            this.InitializeComponent();
            // >> radpivotgrid-features-expand-behavior-block_2-cs
            RadPivotGrid pivot = new RadPivotGrid();
            pivot.RowGroupsExpandBehavior = new GroupsExpandBehavior() { Expanded = false, UpToLevel = 2 };
            pivot.ColumnGroupsExpandBehavior = new GroupsExpandBehavior() { Expanded = false };
            // << radpivotgrid-features-expand-behavior-block_2-cs
        }



        // >> radpivotgrid-features-expand-behavior-block_3-cs
        public void ExpandGroupsButton_Click(object sender, RoutedEventArgs e)
        {
            (this.pivot.RowGroupsExpandBehavior as GroupsExpandBehavior).Expanded = true;
            (this.pivot.ColumnGroupsExpandBehavior as GroupsExpandBehavior).Expanded = true;
            this.pivot.DataProvider.Refresh();
        }

        private void CollapseGroupsButton_Click(object sender, RoutedEventArgs e)
        {
            (this.pivot.RowGroupsExpandBehavior as GroupsExpandBehavior).Expanded = false;
            (this.pivot.ColumnGroupsExpandBehavior as GroupsExpandBehavior).Expanded = false;
            this.pivot.DataProvider.Refresh();
        }
        // << radpivotgrid-features-expand-behavior-block_3-cs

    }
}