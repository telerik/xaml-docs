using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.RibbonView
{
    public partial class FeaturesRibbonControlsRibbonGallery : Window
    {
        public FeaturesRibbonControlsRibbonGallery()
        {
            this.InitializeComponent();
        }

        // >> radribbonview-features-ribbon-controls-ribbon-gallery-block_8-cs
        private void QuickStyles_ActivatePreview(object sender, Telerik.Windows.RadRoutedEventArgs e)
        {
            // Grab the RadRibbonGallery object
            RadRibbonGallery gallery = sender as RadRibbonGallery;
            // Get the selected item
            RadGalleryItem selectedItem = gallery.SelectedItem as RadGalleryItem;
        }
        private void QuickStyles_DeactivatePreview(object sender, Telerik.Windows.RadRoutedEventArgs e)
        {
            // Grab the RadRibbonGallery object
            RadRibbonGallery gallery = sender as RadRibbonGallery;
            // Get the selected item
            RadGalleryItem selectedItem = gallery.SelectedItem as RadGalleryItem;
        }
        // << radribbonview-features-ribbon-controls-ribbon-gallery-block_8-cs

    }
}