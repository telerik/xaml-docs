using Telerik.Windows.Controls;
using System.Windows;
using System;
using System.Collections.ObjectModel;

namespace WpfApplication.SamplesCS.Virtualgrid
{
    public partial class GettingStartedGettingStarted : Window
    {
        private ObservableCollection<object> myCollection = new ObservableCollection<object>();

        public GettingStartedGettingStarted()
        {
            this.InitializeComponent();
        }
        // >> radvirtualgrid-getting-started-getting-started-block_3-cs
        private void virtualGrid_CellValueNeeded(object sender,
                Telerik.Windows.Controls.VirtualGrid.CellValueEventArgs e)
        {
            e.Value = String.Format("{0}.{1}", e.RowIndex, e.ColumnIndex);
        }
        // << radvirtualgrid-getting-started-getting-started-block_3-cs

        private void Block4()
        {
            // >> radvirtualgrid-getting-started-getting-started-block_4-cs
            this.VirtualGrid.DataProvider = new Telerik.Windows.Controls.VirtualGrid.DataProvider(this.myCollection);
            // << radvirtualgrid-getting-started-getting-started-block_4-cs
        }

    }
}