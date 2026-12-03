using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.FileDialogs
{
    public partial class FeaturesNetworkLocations : Window
    {
        public FeaturesNetworkLocations()
        {
            this.InitializeComponent();
        }

        private Window theHostWindowInstance;

        private void Example1Method()
        {
            // >> radfiledialogs-features-network-locations-block_1-cs
            RadOpenFileDialog openFileDialog = new RadOpenFileDialog();
            openFileDialog.Owner = theHostWindowInstance;
            openFileDialog.ShowNetworkLocations = true;
            openFileDialog.ShowDialog();
            // << radfiledialogs-features-network-locations-block_1-cs
        }
    }
}