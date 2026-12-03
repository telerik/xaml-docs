using System.Windows;
using Telerik.Windows.Controls;
using Telerik.Windows.Data;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class FeaturesOverviewFiltering : Window
    {
        public FeaturesOverviewFiltering()
        {
            this.InitializeComponent();

            // >> radgridview-features-overview-filtering-block_2-cs
            FilterDescriptor descriptor = new FilterDescriptor();
            descriptor.Member = "Country";
            descriptor.Operator = FilterOperator.IsEqualTo;
            descriptor.Value = "Germany";
            this.radGridView.FilterDescriptors.Add(descriptor);
            // << radgridview-features-overview-filtering-block_2-cs
        }
    }
}