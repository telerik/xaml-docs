using Telerik.Windows.Controls;
using System.Windows;
using System.Collections.ObjectModel;

namespace WpfApplication.SamplesCS.NavigationView
{
    public partial class HowToScrollintoview : Window
    {
        public HowToScrollintoview()
        {
            this.InitializeComponent();
        }

        // >> radnavigationview-how-to-scrollintoview-block_1-cs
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

                for (int i = 1; i <= 50; i++)
                {
                    this.Items.Add(new NavigationItemModel() { Title = "Item " + i });
                }
            }
        }
        // << radnavigationview-how-to-scrollintoview-block_1-cs

        // >> radnavigationview-how-to-scrollintoview-block_3-cs
        private void ScrollItemIntoView(object sender, RoutedEventArgs e)
        {
            //this.navigationView.ScrollIntoView(this.navigationView.Items[15]);
            this.navigationView.ScrollIntoView(15);
        }
        // << radnavigationview-how-to-scrollintoview-block_3-cs

    }
}