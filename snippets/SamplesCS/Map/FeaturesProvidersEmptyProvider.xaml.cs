using System.Windows;
using Telerik.Windows.Controls;
using Telerik.Windows.Controls.Map;

namespace WpfApplication.SamplesCS.Map
{
    public partial class FeaturesProvidersEmptyProvider : Window
    {
        public FeaturesProvidersEmptyProvider()
        {
            this.InitializeComponent();
            // >> radmap-features-providers-empty-provider-block_2-cs
            EmptyProvider provider = new EmptyProvider();
            this.radMap.Provider = provider;
            // << radmap-features-providers-empty-provider-block_2-cs
        }



    }
}