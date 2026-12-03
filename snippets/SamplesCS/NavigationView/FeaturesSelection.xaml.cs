using Telerik.Windows.Controls;
using System.Windows;
using System.Collections.ObjectModel;

namespace WpfApplication.SamplesCS.NavigationView
{
    public partial class FeaturesSelection : Window
    {
        public FeaturesSelection()
        {
            this.InitializeComponent();
            // >> radnavigationview-features-selection-block_1-cs
            var selectedItem = this.navigationView.SelectedItem as RadNavigationViewItem;
            // << radnavigationview-features-selection-block_1-cs

            // >> radnavigationview-features-selection-block_2-cs
            var navigationModel = this.navigationView.SelectedItem as NavigationItemModel;
            // << radnavigationview-features-selection-block_2-cs
        }



        // >> radnavigationview-features-selection-block_3-cs
        public class NavigationItemModel
        {
            public string Title { get; set; }
        }

        public class MainViewModel
        {
            public ObservableCollection<NavigationItemModel> Items { get; set; }

            public MainViewModel()
            {
                this.Items = new ObservableCollection<NavigationItemModel>();

                for (int i = 1; i <= 3; i++)
                {
                    this.Items.Add(new NavigationItemModel() { Title = "Item " + i });
                }
            }
        }
        // << radnavigationview-features-selection-block_3-cs

    }
}