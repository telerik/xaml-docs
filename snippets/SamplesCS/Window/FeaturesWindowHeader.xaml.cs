using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.RadWindowCode
{
    public partial class FeaturesWindowHeader : Window
    {
        public FeaturesWindowHeader()
        {
            this.InitializeComponent();
        }

        private void SetHeaderText()
        {
            // >> radwindow-features-window-header-block_1-cs
            RadWindow radWindow = new RadWindow();
            radWindow.Header = "My RadWindow";
            // << radwindow-features-window-header-block_1-cs
        }

        private void SetHeaderTemplate()
        {
            // >> radwindow-features-window-header-block_4-cs
            RadWindow radWindow = new RadWindow();
            radWindow.HeaderTemplate = this.Resources["WindowHeaderTemplate"] as DataTemplate;
            // << radwindow-features-window-header-block_4-cs
        }

    }
}