using Telerik.Windows.Controls;
using System.Windows;
using System.Collections;

namespace WpfApplication.SamplesCS.RibbonView
{
    public partial class FeaturesRibbonControlsRibbonTab : Window
    {
        public FeaturesRibbonControlsRibbonTab()
        {
            this.InitializeComponent();
            // >> radribbonview-features-ribbon-controls-ribbon-tab-block_3-cs
            RadRibbonTab currentlySelectedTab = radRibbonView.SelectedTab;
            // << radribbonview-features-ribbon-controls-ribbon-tab-block_3-cs
        }



        // >> radribbonview-features-ribbon-controls-ribbon-tab-block_6-cs
        private void radRibbonView_PreviewSelectionChanged(object sender, RadSelectionChangedEventArgs e)
        {
            // Get the ribbonView
            RadRibbonView ribbonView = sender as RadRibbonView;
            //Get the selected items
            IList selectedItems = e.AddedItems;
            //Get the unselected items
            IList unselectedItems = e.RemovedItems;
            // Cancel the selection
            e.Handled = true;
        }
        // << radribbonview-features-ribbon-controls-ribbon-tab-block_6-cs

        // >> radribbonview-features-ribbon-controls-ribbon-tab-block_9-cs
        private void radRibbonView_SelectionChanged(object sender, RadSelectionChangedEventArgs e)
        {
            // Get the ribbonView
            RadRibbonView ribbonView = sender as RadRibbonView;
            //Get the selected items
            IList selectedItems = e.AddedItems;
            //Get the unselected items
            IList unselectedItems = e.RemovedItems;
        }
        // << radribbonview-features-ribbon-controls-ribbon-tab-block_9-cs

    }
}