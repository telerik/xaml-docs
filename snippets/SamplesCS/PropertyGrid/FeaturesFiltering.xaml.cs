using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Controls.Data.PropertyGrid;

namespace WpfApplication.SamplesCS.PropertyGrid
{
    public partial class FeaturesFiltering : Window
    {
        public FeaturesFiltering()
        {
            this.InitializeComponent();
        }


    }

    // >> radpropertygrid-features-filtering-block_2-cs
    public class MyPropertyDefinition : PropertyDefinition
    {
        public override bool IsFiltered
        {
            get
            {
                if (!string.IsNullOrEmpty(this.SearchString))
                {
                    return this.Value.ToString().Contains(this.SearchString) || this.DisplayName.Contains(this.SearchString);
                }
                else
                {
                    return true;
                }
            }
        }
    }
    // << radpropertygrid-features-filtering-block_2-cs
}