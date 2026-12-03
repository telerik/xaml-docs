using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Controls.VirtualGrid;

namespace WpfApplication.SamplesCS.Virtualgrid
{
    public partial class FeaturesInsertAndRemoveData : Window
    {
        public FeaturesInsertAndRemoveData()
        {
            this.InitializeComponent();
        }

        // >> radvirtualgrid-features-insert-and-remove-data-block_1-cs
        private void VirtualGrid_Deleting(object sender, VirtualGridDeletingEventArgs e)
        {
        }
        // << radvirtualgrid-features-insert-and-remove-data-block_1-cs

        // >> radvirtualgrid-features-insert-and-remove-data-block_2-cs
        private void VirtualGrid_Deleted(object sender, VirtualGridDeletedEventArgs e)
        {
        }
        // << radvirtualgrid-features-insert-and-remove-data-block_2-cs

    }
}