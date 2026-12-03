using Telerik.Windows.Controls;
using System.Windows;
using Microsoft.OData.Client;
using Telerik.Windows.Data;

namespace WpfApplication.SamplesCS.DataServiceDataSource
{
    public partial class Mvvm : Window
    {
        public Mvvm()
        {
            this.InitializeComponent();
        }
    }
}

namespace WpfApplication.SamplesCS.DataServiceDataSource.MvvmNS
{
    public class Order : System.ComponentModel.INotifyPropertyChanged
    {
        public event System.ComponentModel.PropertyChangedEventHandler PropertyChanged;
    }

    public class MyNorthwindContext : Microsoft.OData.Client.DataServiceContext
    {
        public MyNorthwindContext()
            : base(new System.Uri("http://services.odata.org/Northwind/Northwind.svc", System.UriKind.Absolute))
        {
        }

        public Microsoft.OData.Client.DataServiceQuery<Order> Orders
        {
            get { return this.CreateQuery<Order>("Orders"); }
        }
    }

    // >> raddataservicedatasource-mvvm-example_1_creating_the_viewmodel_class-cs

    public class MainViewModel : ViewModelBase
    {
        private MyNorthwindContext ordersContext;
        private DataServiceQuery<Order> ordersQuery;
        private QueryableDataServiceCollectionView<Order> ordersView;

        public MainViewModel()
        {
            this.ordersContext = new MyNorthwindContext();
            this.ordersQuery = ordersContext.Orders;
            this.ordersView = new QueryableDataServiceCollectionView<Order>(this.ordersContext, this.ordersQuery);
            this.ordersView.AutoLoad = true;
        }

        public QueryableDataServiceCollectionView<Order> OrdersView
        {
            get { return this.ordersView; }
            set
            {
                if (this.ordersView != value)
                {
                    this.ordersView = value;
                    this.OnPropertyChanged("OrdersView");
                }
            }
        }
    }
    // << raddataservicedatasource-mvvm-example_1_creating_the_viewmodel_class-cs
}