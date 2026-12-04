using Telerik.Windows.Controls;
using Telerik.Windows.Controls.Docking;
using System.Linq;
using System.Windows;

namespace WpfApplication.SamplesCS.Docking
{
    public partial class FeaturesNavigator : Window
    {
        public FeaturesNavigator()
        {
            this.InitializeComponent();
        }

        // >> raddocking-features-navigator-example_2_handling_the_opening_event-cs
        private void DockingNavigator_Opening(object sender, NavigatorOpeningEventArgs e)
        {
            var navigatorViewModel = (sender as DockingNavigator).DataContext as NavigatorViewModel;

            // Preventing a specific pane from being shown in the navigator
            var itemToRemove = navigatorViewModel.ItemModels.FirstOrDefault(m => m.Header.ToString() == "Pane 1");
            navigatorViewModel.ItemModels.Remove(itemToRemove);
        }
        // << raddocking-features-navigator-example_2_handling_the_opening_event-cs
    }
}