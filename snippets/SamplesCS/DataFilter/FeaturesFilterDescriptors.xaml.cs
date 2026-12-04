using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Data;

namespace WpfApplication.SamplesCS.DataFilter
{
    public partial class FeaturesFilterDescriptors : Window
    {
        public FeaturesFilterDescriptors()
        {
            this.InitializeComponent();
        }

        private void SetupFilterDescriptors()
        {
            // >> raddatafilter-features-filter-descriptors-block_2-cs

            this.radDataFilter.Source = SampleData.GetEmployees();
            this.radDataFilter.FilterDescriptors.Add(new FilterDescriptor("Name", FilterOperator.Contains, "m"));
            // << raddatafilter-features-filter-descriptors-block_2-cs
        }
    }
}