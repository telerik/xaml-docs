using System.Globalization;
using System.Windows;
using Telerik.Pivot.Core;
using Telerik.Windows.Controls;

namespace WpfApplication.SamplesCS.PivotGrid
{
    public partial class FeaturesLocaldatasourceproviderCultureSupport : Window
    {
        public FeaturesLocaldatasourceproviderCultureSupport()
        {
            this.InitializeComponent();
            // >> radpivotgrid-features-localdatasourceprovider-culture-support-block_2-cs
            var dataProvider = new LocalDataSourceProvider { Culture = new CultureInfo("en-US") };
            // << radpivotgrid-features-localdatasourceprovider-culture-support-block_2-cs

            // >> radpivotgrid-features-localdatasourceprovider-culture-support-block_4-cs
            var provider = this.Resources["LocalDataProvider"] as LocalDataSourceProvider;
            var itemsSource = provider.ItemsSource;
            provider.ItemsSource = null;
            provider.Culture = new CultureInfo("fr-FR");
            provider.ItemsSource = itemsSource;
            // << radpivotgrid-features-localdatasourceprovider-culture-support-block_4-cs
        }



    }
}