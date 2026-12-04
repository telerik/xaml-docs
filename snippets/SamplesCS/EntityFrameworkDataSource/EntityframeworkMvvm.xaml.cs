using Telerik.Windows.Controls;
using System.Windows;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System;
using System.Data.Entity;
using Telerik.Windows.Data;
using System.Data.Entity.Infrastructure;
using System.Collections.ObjectModel;

namespace WpfApplication.SamplesCS.EntityFrameworkDataSource
{
    public partial class EntityframeworkMvvm : Window
    {
        public EntityframeworkMvvm()
        {            
            this.InitializeComponent();
        }

        // >> radentityframeworkdatasource-entityframework-mvvm-example_1_defining_the_models_dbcontext_and_viewmodel-cs

        public class Customer
        {
            [Key]
            [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
            public int CustomerId { get; set; }
            public string FirstName { get; set; }
            public string LastName { get; set; }
            public virtual List<Order> Orders { get; set; }
        }

        public class Order
        {
            [Key]
            [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
            public int Id { get; set; }
            public DateTime Date { get; set; }

            public int CustomerId { get; set; }

            [ForeignKey("CustomerId")]
            public virtual Customer Customer { get; set; }
        }

        public class MyContext : DbContext
        {
            public MyContext(string connString) : base(connString)
            {
            }

            public DbSet<Customer> Customers { get; set; }
            public DbSet<Order> Orders { get; set; }
        }

        // << radentityframeworkdatasource-entityframework-mvvm-example_1_defining_the_models_dbcontext_and_viewmodel-cs

        // >> radentityframeworkdatasource-entityframework-mvvm-example_2_defining_the_viewmodel-cs

        public class ViewModel : ViewModelBase
        {
            private QueryableEntityCollectionView<Customer> entityCollectionView;

            private MyContext context;

            public ViewModel()
            {
                // You might need to update the connection string to suit the setup on your machine 
                this.context = new MyContext(@"Data Source=.\SQLEXPRESS;Initial Catalog=CustomerDB;Integrated security=true");
                this.SaveCommand = new DelegateCommand(Save);

                this.AddData(context);
                this.EntityCollectionView = new QueryableEntityCollectionView<Customer>(((IObjectContextAdapter)context).ObjectContext, "Customers", new Collection<string>() { "Orders" });
            }

            public DelegateCommand SaveCommand { get; }

            public QueryableEntityCollectionView<Customer> EntityCollectionView
            {
                get { return entityCollectionView; }
                set
                {
                    this.entityCollectionView = value;
                    this.OnPropertyChanged(() => this.EntityCollectionView);
                }
            }

            private void AddData(MyContext context)
            {
                for (int i = 1; i <= 25; i++)
                {
                    var customer = new Customer() { FirstName = "First Name " + i, LastName = "Last Name" + i };

                    for (int j = 1; j <= 10; j++)
                    {
                        var order = new Order() { CustomerId = i, Customer = customer, Date = DateTime.Today.AddDays(-j) };
                        context.Orders.Add(order);
                    }
                    context.Customers.Add(customer);
                }

                context.SaveChanges();
            }

            public void Save(object obj)
            {
                this.context.SaveChanges();
            }
        }
        // << radentityframeworkdatasource-entityframework-mvvm-example_2_defining_the_viewmodel-cs
    }
    class MyEntityModel : DbContext
    { }
    class ViewModel
    {

    }

}