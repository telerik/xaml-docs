using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.DataServiceDataSource
{
    public partial class Crud : Window
    {
        public Crud()
        {
            this.InitializeComponent();
        }

        private RadDataServiceDataSource CustomersDataSource
        {
            get { return this.customersDataSource; }
        }

        // >> raddataservicedatasource-crud-example_2_submit_the_changes_in_the_view-cs
        private void SubmitButton_Click(object sender, RoutedEventArgs e)
        {
            this.CustomersDataSource.SubmitChanges();
        }
        // << raddataservicedatasource-crud-example_2_submit_the_changes_in_the_view-cs

        // >> raddataservicedatasource-crud-example_3_submit_the_changes_in_the_view-cs
        private void RejectButton_Click(object sender, RoutedEventArgs e)
        {
            this.CustomersDataSource.RejectChanges();
        }
        // << raddataservicedatasource-crud-example_3_submit_the_changes_in_the_view-cs
    }
}