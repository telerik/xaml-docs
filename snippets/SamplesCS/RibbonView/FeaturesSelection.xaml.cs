using Telerik.Windows.Controls;
using System.Windows;
using System.Collections;

namespace WpfApplication.SamplesCS.RibbonView
{
    public partial class FeaturesSelection : Window
    {
        public FeaturesSelection()
        {
            this.InitializeComponent();
        }

        // >> radribbonview-features-selection-block_2-cs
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
        private void radRibbonView_SelectionChanged(object sender, RadSelectionChangedEventArgs e)
        {
            // Get the ribbonView
            RadRibbonView ribbonView = sender as RadRibbonView;
            //Get the selected items
            IList selectedItems = e.AddedItems;
            //Get the unselected items
            IList unselectedItems = e.RemovedItems;
        }
        // << radribbonview-features-selection-block_2-cs

    }
}