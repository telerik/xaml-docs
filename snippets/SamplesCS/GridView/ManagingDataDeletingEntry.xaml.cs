using Telerik.Windows.Controls;
using System.Windows;
using System.Collections.ObjectModel;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class ManagingDataDeletingEntry : Window
    {
        public ManagingDataDeletingEntry()
        {
            this.InitializeComponent();
        }

        public class Employee
        {

        }

        // >> radgridview-managing-data-deleting-entry-block_2-cs
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            ObservableCollection<Employee> itemsToRemove = new ObservableCollection<Employee>();

            foreach (Employee item in this.radGridView.SelectedItems)
            {
                itemsToRemove.Add(item);
            }
            foreach (Employee item in itemsToRemove)
            {
                ((ObservableCollection<Employee>)this.radGridView.ItemsSource).Remove(item);
            }
        }
        // << radgridview-managing-data-deleting-entry-block_2-cs

        // >> radgridview-managing-data-deleting-entry-block_3-cs
        private void Button2_Click(object sender, RoutedEventArgs e)
        {
            if (this.radGridView.SelectedItems.Count == 0)
            {
                return;
            }

            ObservableCollection<Employee> itemsToRemove = new ObservableCollection<Employee>();

            //Remove the items from the RadGridView
            foreach (var item in this.radGridView.SelectedItems)
            {
                itemsToRemove.Add(item as Employee);
            }
            foreach (var item in itemsToRemove)
            {
                ((ObservableCollection<Employee>)this.radGridView.ItemsSource).Remove(item as Employee);
            }
        }
        // << radgridview-managing-data-deleting-entry-block_3-cs
    }
}