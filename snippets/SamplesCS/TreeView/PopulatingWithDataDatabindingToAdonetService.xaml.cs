using Telerik.Windows.Controls;
using System.Windows;
using System;
using System.Collections.ObjectModel;
using System.Collections.Generic;
using WpfApplication.SamplesCS.TreeView.PopulatingWithDataDatabindingToAdonetServiceStage5;

namespace WpfApplication.SamplesCS.TreeView.PopulatingWithDataDatabindingToAdonetServiceModel
{
    public class NorthwindDataSource
    {
        internal static void BeginLoadingProducts(Categories category)
        {
            throw new NotImplementedException();
        }
    }
    public class Categories
    {
        public int CategoryID { get; set; }
        public ObservableCollection<Products> Products { get; set; }
    }

    public class Products
    {
        public string ProductName { get; set; }
    }

    public class DataServiceQuery<T>
    {
        public IAsyncResult BeginExecute(AsyncCallback callback, object state)
        {
            return null;
        }

        public IEnumerable<T> EndExecute(IAsyncResult result)
        {
            return null;
        }

        public IEnumerable<T> Execute()
        {
            return null;
        }

        public DataServiceQuery<T> Expand(string path)
        {
            return this;
        }
    }

    public class NorthwindEntities
    {
        public NorthwindEntities()
        {
        }

        public NorthwindEntities(Uri serviceRoot)
        {
        }

        public DataServiceQuery<Categories> Categories
        {
            get { return new DataServiceQuery<Categories>(); }
        }

        public DataServiceQuery<T> CreateQuery<T>(string entitySetName)
        {
            return new DataServiceQuery<T>();
        }
    }
}

namespace WpfApplication.SamplesCS.TreeView.PopulatingWithDataDatabindingToAdonetServiceStage1
{
    using WpfApplication.SamplesCS.TreeView.PopulatingWithDataDatabindingToAdonetServiceModel;

    // >> radtreeview-populating-with-data-databinding-to-adonet-service-block_2-cs
    public class NorthwindDataSource
    {
    }
    // << radtreeview-populating-with-data-databinding-to-adonet-service-block_2-cs
}

namespace WpfApplication.SamplesCS.TreeView.PopulatingWithDataDatabindingToAdonetServiceStage2
{
    using WpfApplication.SamplesCS.TreeView.PopulatingWithDataDatabindingToAdonetServiceModel;

    public partial class NorthwindDataSource
    {
        // >> radtreeview-populating-with-data-databinding-to-adonet-service-block_4-cs
        private NorthwindEntities northwindEntity;

        public NorthwindDataSource()
        {
            this.northwindEntity = new NorthwindEntities(new Uri("Enter your service address here"));
            this.Categories = new ObservableCollection<Categories>();
        }

        public ObservableCollection<Categories> Categories
        {
            get;
            set;
        }
        // << radtreeview-populating-with-data-databinding-to-adonet-service-block_4-cs
    }

    public partial class NorthwindDataSource
    {
        // >> radtreeview-populating-with-data-databinding-to-adonet-service-block_10-cs
        private static void EntitiesLoaded<T>(IAsyncResult result, Collection<T> entities)
        {
            DataServiceQuery<T> query = result.AsyncState as DataServiceQuery<T>;
            foreach (T entity in query.EndExecute(result))
            {
                entities.Add(entity);
            }
        }
        // << radtreeview-populating-with-data-databinding-to-adonet-service-block_10-cs

        private void WireUpBeginExecute()
        {
            // >> radtreeview-populating-with-data-databinding-to-adonet-service-block_6-cs
            northwindEntity.Categories.BeginExecute(
                (IAsyncResult result) => EntitiesLoaded<Categories>(result, this.Categories),
                northwindEntity.Categories);
            // << radtreeview-populating-with-data-databinding-to-adonet-service-block_6-cs
        }
    }
}

namespace WpfApplication.SamplesCS.TreeView.PopulatingWithDataDatabindingToAdonetServiceStage3
{
    using WpfApplication.SamplesCS.TreeView.PopulatingWithDataDatabindingToAdonetServiceModel;

    public class NorthwindDataSource
    {
        private NorthwindEntities northwindEntity;
        public ObservableCollection<Categories> Categories { get; set; }

        private void LoadCategoriesSynchronously()
        {
            // >> radtreeview-populating-with-data-databinding-to-adonet-service-block_8-cs
            foreach (Categories c in northwindEntity.Categories.Execute())
            {
                this.Categories.Add(c);
            }
            // << radtreeview-populating-with-data-databinding-to-adonet-service-block_8-cs
        }
    }
}

namespace WpfApplication.SamplesCS.TreeView.PopulatingWithDataDatabindingToAdonetServiceStage5
{
    using WpfApplication.SamplesCS.TreeView.PopulatingWithDataDatabindingToAdonetServiceModel;

    public class NorthwindDataSource
    {
        private static NorthwindEntities northwindEntity;

        // >> radtreeview-populating-with-data-databinding-to-adonet-service-block_15-cs
        public static void BeginLoadingProducts(Categories category)
        {
            DataServiceQuery<Products> categoryProducts = northwindEntity
                .CreateQuery<Products>(string.Format("Categories({0})/Products", category.CategoryID))
                .Expand("Suppliers")
                .Expand("Categories");
            categoryProducts.BeginExecute(
                (IAsyncResult result) => EntitiesLoaded<Products>(result, category.Products),
                categoryProducts);
        }
        // << radtreeview-populating-with-data-databinding-to-adonet-service-block_15-cs

        // >> radtreeview-populating-with-data-databinding-to-adonet-service-block_17-cs
        public static void LoadProducts(Categories category)
        {
            DataServiceQuery<Products> categoryProducts = northwindEntity
                .CreateQuery<Products>(string.Format("Categories({0})/Products", category.CategoryID))
                .Expand("Suppliers")
                .Expand("Categories");
            category.Products = new ObservableCollection<Products>();
            foreach (Products p in categoryProducts.Execute())
            {
                category.Products.Add(p);
            }
        }
        // << radtreeview-populating-with-data-databinding-to-adonet-service-block_17-cs

        private static void EntitiesLoaded<T>(IAsyncResult result, Collection<T> entities)
        {
        }
    }
}

namespace WpfApplication.SamplesCS.TreeView
{
    using WpfApplication.SamplesCS.TreeView.PopulatingWithDataDatabindingToAdonetServiceModel;

    public partial class PopulatingWithDataDatabindingToAdonetService : Window
    {
        public PopulatingWithDataDatabindingToAdonetService()
        {
            this.InitializeComponent();
        }

        // >> radtreeview-populating-with-data-databinding-to-adonet-service-block_19-cs
        private void radTreeView_LoadOnDemand(object sender, Telerik.Windows.RadRoutedEventArgs e)
        {
            RadTreeViewItem item = e.OriginalSource as RadTreeViewItem;
            Categories category = item.Item as Categories;
            if (category != null)
            {
                NorthwindDataSource.BeginLoadingProducts(category);
            }
            else
            {
                item.IsLoadOnDemandEnabled = false;
            }
        }
        // << radtreeview-populating-with-data-databinding-to-adonet-service-block_19-cs

    }
}
