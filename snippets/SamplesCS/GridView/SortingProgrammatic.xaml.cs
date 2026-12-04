using System.ComponentModel;
using System.Windows;
using Telerik.Windows.Controls;
using Telerik.Windows.Controls.GridView;
using Telerik.Windows.Data;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class SortingProgrammatic : Window
    {
        public SortingProgrammatic()
        {
            this.InitializeComponent();

            // >> radgridview-sorting-programmatic-block_1-cs
            ColumnSortDescriptor csd = new ColumnSortDescriptor()
            {
                Column = this.clubsGrid.Columns["Name"],
                SortDirection = ListSortDirection.Descending
            };
            this.clubsGrid.SortDescriptors.Add(csd);
            // << radgridview-sorting-programmatic-block_1-cs

            // >> radgridview-sorting-programmatic-block_2-cs
            SortDescriptor descriptor = new SortDescriptor();
            descriptor.Member = "Title";
            descriptor.SortDirection = ListSortDirection.Ascending;
            // << radgridview-sorting-programmatic-block_2-cs
        }

        public void DummyMethod1()
        {
            // >> radgridview-sorting-programmatic-block_5-cs
            ColumnSortDescriptor csd = new ColumnSortDescriptor();
            clubsGrid.SortDescriptors.Clear();
            csd.Column = clubsGrid.Columns["Name"];
            csd.SortDirection = ListSortDirection.Descending;
            clubsGrid.SortDescriptors.Add(csd);
            // << radgridview-sorting-programmatic-block_5-cs
        }

        public void DummyMethod2()
        {
            // >> radgridview-sorting-programmatic-block_6-cs
            ColumnSortDescriptor csd = new ColumnSortDescriptor();
            clubsGrid.SortDescriptors.Clear();
            csd.Column = clubsGrid.Columns["Established"];
            csd.SortDirection = ListSortDirection.Descending;
            clubsGrid.SortDescriptors.Add(csd);
            // << radgridview-sorting-programmatic-block_6-cs
        }
    }
}