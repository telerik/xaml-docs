using Telerik.Windows.Controls;
using System.Windows;
using System.Windows.Controls;
using System.Collections.ObjectModel;
using System;
using System.Linq;

namespace WpfApplication.SamplesCS.TreeView
{
    public partial class HowToImplementSearchFilterSort : Window
    {
        RadTreeView radTreeView;
        public HowToImplementSearchFilterSort()
        {
            this.InitializeComponent();
        }
        TextBox searchTextBox;
        class Category
        {
            public string Name { get; set; }
            public string Path { get; set; }
            public ObservableCollection<Product> Products { get; set; }
        }
        class Product
        {
            public string Name { get; set; }
            public string Path { get; set; }
        }
        bool isFiltered;

        // >> radtreeview-how-to-implement-search-filter-sort-block_1-cs
        //the RadTreeView.ItemsSource collection is traversed to find an item by a provided name 
        string searchText = null;
        private void Search(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrEmpty(searchTextBox.Text))
            {
                searchText = searchTextBox.Text.ToLower();
                foreach (Category category in radTreeView.ItemsSource)
                {
                    if (category.Name.ToLower().Contains(searchText))
                    {
                        RadTreeViewItem item = radTreeView.GetItemByPath(category.Path);
                        item.BringIntoView();
                        item.IsSelected = true;
                        return;
                    }
                    foreach (Product product in category.Products)
                    {
                        if (product.Name.ToLower().Contains(searchText))
                        {
                            RadTreeViewItem item = radTreeView.GetItemByPath(category.Path + "\\" + product.Path);
                            item.BringIntoView();
                            item.IsSelected = true;
                            return;
                        }
                    }
                }
            }
            isFiltered = false;
        }
        // << radtreeview-how-to-implement-search-filter-sort-block_1-cs
        TextBox filterTextBox;
        class SampleDataSource : ObservableCollection<Category>
        { }

        // >> radtreeview-how-to-implement-search-filter-sort-block_3-cs
        //the SampleDataSource collection is dynamically filtered to display only those items matching the filter criteria   
        string filterText = null;
        private void filterTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (!String.IsNullOrEmpty(filterTextBox.Text))
            {
                filterText = filterTextBox.Text == " Enter product name" ? "" : filterTextBox.Text;
                radTreeView.ItemsSource = FilterCollection(new SampleDataSource(), filterText);
            }
            else
            {
                radTreeView.ItemsSource = new SampleDataSource();
                filterText = null;
            }
            isFiltered = true;
        }

        //this method filters a business collection   
        private ObservableCollection<Category> FilterCollection(ObservableCollection<Category> collection, string filterText)
        {
            foreach (Category category in collection)
            {
                category.Products = new ObservableCollection<Product>(category.Products.Where(p => p.Name.ToLower().Contains(filterText)));
            }
            return new ObservableCollection<Category>(collection.Where(cat => (cat.Name.ToLower().Contains(filterText) && cat.Products.Count == 0) || cat.Products.Count > 0));
        }
        // << radtreeview-how-to-implement-search-filter-sort-block_3-cs
        RadComboBox sortingComboBox;
        // >> radtreeview-how-to-implement-search-filter-sort-block_5-cs
        //When the Sorting ComboBox selection is changed, the SampleDataSource collection is sorted accordingly        
        private void sortingComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if ((sortingComboBox.SelectedItem as RadComboBoxItem).Content.Equals("Category name"))
            {
                if (filterText != null)
                {
                    radTreeView.ItemsSource = FilterCollection(new SampleDataSource(), filterText).OrderBy(c => c.Name);
                }
                else
                {
                    radTreeView.ItemsSource = new SampleDataSource().OrderBy(c => c.Name);
                }
            }
            else
            {
                if (filterText != null)
                {
                    radTreeView.ItemsSource = FilterCollection(new SampleDataSource(), filterText).OrderBy(c => c.Products.Count);
                }
                else
                {
                    radTreeView.ItemsSource = new SampleDataSource().OrderBy(c => c.Products.Count);
                }
            }
            isFiltered = false;
        }
        // << radtreeview-how-to-implement-search-filter-sort-block_5-cs

    }
}