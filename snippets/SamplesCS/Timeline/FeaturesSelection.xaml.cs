using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.Timeline
{
    public partial class FeaturesSelection : Window
    {
        public FeaturesSelection()
        {
            this.InitializeComponent();
        }

        // >> radtimeline-features-selection-block_2-cs
        private void RadTimeline_SelectionChanged(object sender, SelectionChangeEventArgs e)
        {
            var selectedItem = (sender as RadTimeline).SelectedItem;

            if (selectedItem != null)
            {
                //Do something with the selected item.
            }
        }
        // << radtimeline-features-selection-block_2-cs

    }
}