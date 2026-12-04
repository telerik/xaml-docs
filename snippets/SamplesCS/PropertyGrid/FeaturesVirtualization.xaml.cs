using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.PropertyGrid
{
    public partial class FeaturesVirtualization : Window
    {
        public FeaturesVirtualization()
        {
            this.InitializeComponent();
            // >> radpropertygrid-features-virtualization-block_2-cs
            this.propertyGrid1.Item = this.GetVeryLargeDataSource();
            // << radpropertygrid-features-virtualization-block_2-cs
        }
        object GetVeryLargeDataSource()
        {
            return "asd";
        }


    }
}