using Telerik.Windows.Controls;
using System.Windows;
using System;
using System.Linq;
using Telerik.Windows.Controls.Data.PropertyGrid;

namespace WpfApplication.SamplesCS.PropertyGrid
{
    public partial class FeaturesScrolling : Window
    {
        public FeaturesScrolling()
        {
            this.InitializeComponent();
        }

        // >> radpropertygrid-features-scrolling-block_2-cs
        private void Button1_Click(object sender, RoutedEventArgs e)
        {
            var propertyDefinition = this.PropertyGrid1.PropertyDefinitions.Where(x => x.DisplayName == "IsMarried").FirstOrDefault();
            if (propertyDefinition != null)
            {
                PropertyGrid1.ScrollIntoViewAsync(propertyDefinition, new Action<PropertyGridField>(f => f.IsSelected = true));
            }
        }
        // << radpropertygrid-features-scrolling-block_2-cs

    }
}