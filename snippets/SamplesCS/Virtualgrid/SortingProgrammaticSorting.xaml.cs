using Telerik.Windows.Controls;
using System.Windows;
using System.Collections.Generic;
using System.Linq;
using Telerik.Windows.Data;
using Telerik.Windows.Controls.VirtualGrid;

namespace WpfApplication.SamplesCS.Virtualgrid
{
    public partial class SortingProgrammaticSorting : Window
    {
        private IEnumerable<Club> clubsSource = Club.GetClubs();

        public SortingProgrammaticSorting()
        {
            this.InitializeComponent();
        }

        // >> radvirtualgrid-sorting-programmatic-sorting-block_1-cs
        private void VirtualGrid_DataMemberNeeded(object sender, DataMemberEventArgs e)
        {
            if (e.ColumnIndex == 0)
            {
                e.IsSortable = true;
                e.DataType = typeof(string);
                e.MemberName = "Name";
            }
        }
        // << radvirtualgrid-sorting-programmatic-sorting-block_1-cs

        // >> radvirtualgrid-sorting-programmatic-sorting-block_2-cs
        private void VirtualGrid_SortDescriptorPreparing(object sender, SortingEventArgs e)
        {
            if (e.ColumnIndex == 0)
            {
                e.Cancel = true;
            }
        }
        // << radvirtualgrid-sorting-programmatic-sorting-block_2-cs

        // >> radvirtualgrid-sorting-programmatic-sorting-block_3-cs
        private void VirtualGrid_SortDescriptorPrepared(object sender, SortedEventArgs e)
        {
            SortDescriptorCollection sortDescriptorCollection = new SortDescriptorCollection();
            sortDescriptorCollection.Add(e.ColumnSortDescriptor);

            clubsSource.AsQueryable().Sort(sortDescriptorCollection);
        }
        // << radvirtualgrid-sorting-programmatic-sorting-block_3-cs

    }
}