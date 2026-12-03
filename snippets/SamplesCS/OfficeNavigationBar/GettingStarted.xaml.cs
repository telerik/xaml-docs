using Telerik.Windows.Controls;
using System.Windows;
using System.Collections.ObjectModel;

namespace WpfApplication.SamplesCS.OfficeNavigationBar
{
    public partial class GettingStarted : Window
    {
        public GettingStarted()
        {
            this.InitializeComponent();
        }

        private void Block3Method()
        {
            // >> radofficenavigationbar-getting-started-block_3-cs
            RadOfficeNavigationBar radOfficeNavigationBar = new RadOfficeNavigationBar();

            radOfficeNavigationBar.Items.Add(new RadOfficeNavigationBarItem() { Content = "Item 1" });
            radOfficeNavigationBar.Items.Add(new RadOfficeNavigationBarItem() { Content = "Item 2" });
            radOfficeNavigationBar.Items.Add(new RadOfficeNavigationBarItem() { Content = "Item 3" });
            // << radofficenavigationbar-getting-started-block_3-cs
        }

    }
}

namespace WpfApplication.SamplesCS.OfficeNavigationBar.GettingStartedModels
{
    // >> radofficenavigationbar-getting-started-block_4-cs
    public class ItemModel
    {
        public string Name { get; set; }
    }
    // << radofficenavigationbar-getting-started-block_4-cs

    // >> radofficenavigationbar-getting-started-block_5-cs
    public class ItemsViewModel
    {
        public ItemsViewModel()
        {
            this.ItemModels = new ObservableCollection<ItemModel>
            {
                new ItemModel() { Name = "Mail" },
                new ItemModel() { Name = "Calendar" },
                new ItemModel() { Name = "People" }
            };
        }

        public ObservableCollection<ItemModel> ItemModels { get; set; }
    }
    // << radofficenavigationbar-getting-started-block_5-cs
}