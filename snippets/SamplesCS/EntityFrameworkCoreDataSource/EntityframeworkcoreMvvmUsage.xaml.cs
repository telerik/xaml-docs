using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Windows;
using Telerik.Windows.Controls;
using Telerik.Windows.Data;
using static WpfApplication.SamplesCS.EntityFrameworkCoreDataSource.EntityframeworkcoreMvvmUsage;

namespace WpfApplication.SamplesCS.EntityFrameworkCoreDataSource
{
    public partial class EntityframeworkcoreMvvmUsage : Window
    {
        public EntityframeworkcoreMvvmUsage()
        {
            this.InitializeComponent();
        }

        // >> radentityframeworkcoredatasource-entityframeworkcore-mvvm-usage-example_1_defining_the_models_and_dbcontext-cs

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

        public class MyContext : Microsoft.EntityFrameworkCore.DbContext
        {

            protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
            {
                // You might need to update the connection string to suit the setup on your machine
                // optionsBuilder.UseSqlServer(@"Data Source=.\SQLEXPRESS;Initial Catalog=CustomerDB;Integrated security=true");
            }

            public DbSet<Customer> Customers { get; set; }
            public DbSet<Order> Orders { get; set; }
        }
        // << radentityframeworkcoredatasource-entityframeworkcore-mvvm-usage-example_1_defining_the_models_and_dbcontext-cs


    }

    // >> radentityframeworkcoredatasource-entityframeworkcore-mvvm-usage-example_2_defining_the_viewmodel-cs

    public class ViewModel : ViewModelBase
    {
        private QueryableEntityCoreCollectionView<Customer> entityCollectionView;

        private MyContext context;

        public ViewModel()
        {
            this.context = new MyContext();
            this.SaveCommand = new DelegateCommand(Save);

            this.AddData(context);
            this.EntityCollectionView = new QueryableEntityCoreCollectionView<Customer>(context, context.Customers, new Collection<string>() { "Orders" });
        }

        public DelegateCommand SaveCommand { get; }

        public QueryableEntityCoreCollectionView<Customer> EntityCollectionView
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
    // << radentityframeworkcoredatasource-entityframeworkcore-mvvm-usage-example_2_defining_the_viewmodel-cs
    public class QueryableEntityCoreCollectionView<T> : ObservableCollection<T> where T : class
    {
        public QueryableEntityCoreCollectionView(MyContext context, DbSet<T> customers, Collection<string> includes)
        {
            var query = customers.AsQueryable();
            foreach (var include in includes)
            {
                query = query.Include(include);
            }
            foreach (var customer in query)
            {
                this.Add(customer);
            }
        }
    }


}