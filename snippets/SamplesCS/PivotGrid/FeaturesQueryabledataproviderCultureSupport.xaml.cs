using System.Globalization;
using System.Windows;
using Telerik.Pivot.Queryable;
using Telerik.Windows.Controls;

namespace WpfApplication.SamplesCS.PivotGrid
{
    public partial class FeaturesQueryabledataproviderCultureSupport : Window
    {
        public FeaturesQueryabledataproviderCultureSupport()
        {
            this.InitializeComponent();
            // >> radpivotgrid-features-queryabledataprovider-culture-support-block_2-cs
            var dataProvider = new QueryableDataProvider { Culture = new CultureInfo("en-US") };
            // << radpivotgrid-features-queryabledataprovider-culture-support-block_2-cs

            // >> radpivotgrid-features-queryabledataprovider-culture-support-block_3-cs
            var provider = this.Resources["QueryableProvider"] as QueryableDataProvider;
            var source = provider.Source;
            provider.Source = null;
            provider.Culture = new CultureInfo("fr-FR");
            provider.Source = source;
            // << radpivotgrid-features-queryabledataprovider-culture-support-block_3-cs
        }



    }
}