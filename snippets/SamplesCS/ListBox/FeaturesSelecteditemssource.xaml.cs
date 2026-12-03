using Telerik.Windows.Controls;
using System.Windows;
using System.Collections.ObjectModel;

namespace WpfApplication.SamplesCS.ListBox
{
    public partial class FeaturesSelecteditemssource : Window
    {
        public FeaturesSelecteditemssource()
        {
            this.InitializeComponent();
        }
    }

    // >> radlistbox-features-selecteditemssource-block_1-cs
    public class Item
    {
        public Item(string name)
        {
            this.Name = name;
        }
        public string Name { get; set; }
    }
    // << radlistbox-features-selecteditemssource-block_1-cs

    public class ViewModel : ViewModelBase
    {
        // >> radlistbox-features-selecteditemssource-block_3-cs
        private ObservableCollection<Item> items;
        private ObservableCollection<Item> selectedItemsSource;
        public ViewModel()
        {
            this.Items = this.GetItems(100);
            this.SelectedItemsSource = new ObservableCollection<Item>() { this.Items[0], this.Items[2], this.Items[4], this.Items[6], this.Items[7] };
        }
        public ObservableCollection<Item> SelectedItemsSource
        {
            get
            {
                return this.selectedItemsSource;
            }
            set
            {
                if (this.selectedItemsSource != value)
                {
                    this.selectedItemsSource = value;
                    this.OnPropertyChanged(() => this.SelectedItemsSource);
                }
            }
        }
        public ObservableCollection<Item> Items
        {
            get
            {
                return this.items;
            }
            set
            {
                if (this.items != value)
                {
                    this.items = value;
                    this.OnPropertyChanged(() => this.Items);
                }
            }
        }
        private ObservableCollection<Item> GetItems(int size)
        {
            var result = new ObservableCollection<Item>();
            for (int i = 0; i < size; i++)
            {
                result.Add(new Item(string.Format("Item {0}", i)));
            }
            return result;
        }
        // << radlistbox-features-selecteditemssource-block_3-cs
    }
}