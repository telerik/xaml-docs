using Telerik.Windows.Controls;
using System.Windows;
using System.Windows.Controls;

namespace WpfApplication.SamplesCS.TaskBoard
{
    public partial class FeaturesSelection : Window
    {
        public FeaturesSelection()
        {
            this.InitializeComponent();
            // >> radtaskboard-features-selection-block_2-cs
            this.radTaskBoard.CanUserSelect = false;
            // << radtaskboard-features-selection-block_2-cs
        }



        // >> radtaskboard-features-selection-block_4-cs
        private void SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var selectedItem = e.AddedItems[0];
        }
        // << radtaskboard-features-selection-block_4-cs

    }
}