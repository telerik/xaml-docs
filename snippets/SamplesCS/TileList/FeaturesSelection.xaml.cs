using Telerik.Windows.Controls;
using System.Windows;
using System.Windows.Controls;

namespace WpfApplication.SamplesCS.TileList
{
    public partial class FeaturesSelection : Window
    {
        public FeaturesSelection()
        {
            this.InitializeComponent();
        }

        // >> radtilelist-features-selection-block_2-cs
        private void EmployeesTileList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (e.RemovedItems.Count == 0)
            {
                MessageBox.Show("Please choose an employee");
            }
        }
        // << radtilelist-features-selection-block_2-cs

    }
}