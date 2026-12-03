using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Controls.Data.PropertyGrid;

namespace WpfApplication.SamplesCS.PropertyGrid
{
    public partial class FeaturesEditModes : Window
    {
        public FeaturesEditModes()
        {
            this.InitializeComponent();
        }

        // >> radpropertygrid-features-edit-modes-block_3-cs
        void RpgBeginningEdit(object sender, PropertyGridBeginningEditEventArgs e)
        {
            // Custom logic
            e.Cancel = true;
        }
        // << radpropertygrid-features-edit-modes-block_3-cs

    }
}