using Telerik.Windows.Controls;
using System.Windows;
using System.Collections;
using Telerik.Windows.Controls.VirtualGrid;

namespace WpfApplication.SamplesCS.Virtualgrid
{
    public partial class FeaturesCustomDataprovider : Window
    {
        private RadVirtualGrid VirtualGrid = new RadVirtualGrid();

        public FeaturesCustomDataprovider()
        {
            this.InitializeComponent();
        }

        // >> radvirtualgrid-features-custom-dataprovider-block_1-cs
        public class CustomDataProvider : DataProvider
        {
            public CustomDataProvider(IEnumerable source) : base(source)
            {
            }
        }
        // << radvirtualgrid-features-custom-dataprovider-block_1-cs

        private void Block3()
        {
            // >> radvirtualgrid-features-custom-dataprovider-block_3-cs
            this.VirtualGrid.DataProvider = new CustomDataProvider(Club.GetClubs());
            // << radvirtualgrid-features-custom-dataprovider-block_3-cs
        }

    }
}