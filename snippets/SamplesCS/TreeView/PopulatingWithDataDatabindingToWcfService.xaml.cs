using Telerik.Windows.Controls;
using System.Windows;
using System;
using System.Collections.ObjectModel;
using System.Collections.Generic;
using System.Linq;
using WpfApplication.SamplesCS.TreeView.PopulatingWithDataDatabindingToWcfServiceStage5;

namespace WpfApplication.SamplesCS.TreeView.PopulatingWithDataDatabindingToWcfServiceModel
{
    public class Categories
    {
        public int CategoryID { get; set; }
        public ObservableCollection<Products> Products { get; set; }
    }

    public class Products
    {
        public string ProductName { get; set; }
        public Categories Categories { get; set; }
    }

    public class LoadCategoriesCompletedEventArgs : EventArgs
    {
    }

    public class LoadProductsByCategoryIdCompletedEventArgs : EventArgs
    {
        public Exception Error { get; set; }
        public IEnumerable<Products> Result { get; set; }
        public object UserState { get; set; }
    }

    public class SampleWcfServiceClient
    {
        public event EventHandler<LoadCategoriesCompletedEventArgs> LoadCategoriesCompleted;
        public void LoadCategoriesAsync() { }
        public IEnumerable<Categories> LoadCategories() { return null; }

        public event EventHandler<LoadProductsByCategoryIdCompletedEventArgs> LoadProductsByCategoryIdCompleted;
        public void LoadProductsByCategoryIdAsync(int categoryId, object userState) { }
        public IEnumerable<Products> LoadProductsByCategoryId(int categoryId) { return null; }

        public event EventHandler<LoadHierarchicalDataCompletedEventArgs> LoadHierarchicalDataCompleted;
        public void LoadHierarchicalDataAsync() { }
    }

    public class LoadHierarchicalDataCompletedEventArgs : EventArgs
    {
        public IEnumerable<WpfApplication.SamplesCS.TreeView.HowToBindWcfServiceLoadOnDemand.TableItem> Result { get; set; }
    }

    public class NorthwindEntities
    {
        public IQueryable<Products> Products
        {
            get { return null; }
        }
    }

    public class OperationContractAttribute : Attribute
    {
    }
}

namespace WpfApplication.SamplesCS.TreeView.PopulatingWithDataDatabindingToWcfServiceStage1
{
    using WpfApplication.SamplesCS.TreeView.PopulatingWithDataDatabindingToWcfServiceModel;

    // >> radtreeview-populating-with-data-databinding-to-wcf-service-block_2-cs
    public class NorthwindDataSource
    {
    }
    // << radtreeview-populating-with-data-databinding-to-wcf-service-block_2-cs
}

namespace WpfApplication.SamplesCS.TreeView.PopulatingWithDataDatabindingToWcfServiceStage2
{
    using WpfApplication.SamplesCS.TreeView.PopulatingWithDataDatabindingToWcfServiceModel;

    // >> radtreeview-populating-with-data-databinding-to-wcf-service-block_3-cs
    public class NorthwindDataSource
    {
        private SampleWcfServiceClient serviceClient;
        public NorthwindDataSource()
        {
            serviceClient = new SampleWcfServiceClient();
            this.Categories = new ObservableCollection<Categories>();
        }
        public ObservableCollection<Categories> Categories
        {
            get;
            set;
        }
    }
    // << radtreeview-populating-with-data-databinding-to-wcf-service-block_3-cs
}

namespace WpfApplication.SamplesCS.TreeView.PopulatingWithDataDatabindingToWcfServiceStage3
{
    using WpfApplication.SamplesCS.TreeView.PopulatingWithDataDatabindingToWcfServiceModel;

    public class NorthwindDataSource
    {
        private SampleWcfServiceClient serviceClient;
        public ObservableCollection<Categories> Categories { get; set; }

        private void serviceClient_LoadCategoriesCompleted(object sender, LoadCategoriesCompletedEventArgs e)
        {
        }

        private void WireUpLoadCategoriesAsync()
        {
            // >> radtreeview-populating-with-data-databinding-to-wcf-service-block_4-cs
            this.serviceClient.LoadCategoriesCompleted += new EventHandler<LoadCategoriesCompletedEventArgs>(serviceClient_LoadCategoriesCompleted);
            this.serviceClient.LoadCategoriesAsync();
            // << radtreeview-populating-with-data-databinding-to-wcf-service-block_4-cs
        }
    }
}

namespace WpfApplication.SamplesCS.TreeView.PopulatingWithDataDatabindingToWcfServiceStage4
{
    using WpfApplication.SamplesCS.TreeView.PopulatingWithDataDatabindingToWcfServiceModel;

    public class NorthwindDataSource
    {
        private SampleWcfServiceClient serviceClient;
        public ObservableCollection<Categories> Categories { get; set; }

        private void LoadCategoriesSynchronously()
        {
            // >> radtreeview-populating-with-data-databinding-to-wcf-service-block_5-cs
            foreach (Categories c in serviceClient.LoadCategories())
            {
                this.Categories.Add(c);
            }
            // << radtreeview-populating-with-data-databinding-to-wcf-service-block_5-cs
        }
    }
}

namespace WpfApplication.SamplesCS.TreeView.PopulatingWithDataDatabindingToWcfServiceStage5
{
    using WpfApplication.SamplesCS.TreeView.PopulatingWithDataDatabindingToWcfServiceModel;

    public class NorthwindDataSource
    {
        private SampleWcfServiceClient serviceClient;

        // >> radtreeview-populating-with-data-databinding-to-wcf-service-block_7-cs
        public void BeginLoadingProducts(Categories category)
        {
            serviceClient.LoadProductsByCategoryIdCompleted += new EventHandler<LoadProductsByCategoryIdCompletedEventArgs>(serviceClient_LoadProductsByCategoryIdCompleted);
            serviceClient.LoadProductsByCategoryIdAsync(category.CategoryID, category);
        }
        private void serviceClient_LoadProductsByCategoryIdCompleted(object sender, LoadProductsByCategoryIdCompletedEventArgs e)
        {
            if (e.Error == null && e.Result != null)
            {
                Categories currentCategory = e.UserState as Categories;
                foreach (Products p in e.Result)
                {
                    currentCategory.Products.Add(p);
                }
            }
        }
        // << radtreeview-populating-with-data-databinding-to-wcf-service-block_7-cs

        // >> radtreeview-populating-with-data-databinding-to-wcf-service-block_8-cs
        public void LoadProducts(Categories category)
        {
            category.Products = new ObservableCollection<Products>();
            foreach (Products p in serviceClient.LoadProductsByCategoryId(category.CategoryID))
            {
                category.Products.Add(p);
            }
        }
        // << radtreeview-populating-with-data-databinding-to-wcf-service-block_8-cs
    }
}

namespace WpfApplication.SamplesCS.TreeView.PopulatingWithDataDatabindingToWcfServiceStage6
{
    using WpfApplication.SamplesCS.TreeView.PopulatingWithDataDatabindingToWcfServiceModel;

    public class NorthwindService
    {
        // >> radtreeview-populating-with-data-databinding-to-wcf-service-block_9-cs
        [OperationContract]
        public List<Products> LoadProductsByCategoryId(int categoryId)
        {
            NorthwindEntities ent = new NorthwindEntities();
            var q = from p in ent.Products
                    where p.Categories.CategoryID == categoryId
                    orderby p.ProductName
                    select p;
            return q.ToList();
        }
        // << radtreeview-populating-with-data-databinding-to-wcf-service-block_9-cs
    }
}

namespace WpfApplication.SamplesCS.TreeView
{
    using WpfApplication.SamplesCS.TreeView.PopulatingWithDataDatabindingToWcfServiceModel;

    public partial class PopulatingWithDataDatabindingToWcfService : Window
    {
        public PopulatingWithDataDatabindingToWcfService()
        {
            this.InitializeComponent();
        }

        // >> radtreeview-populating-with-data-databinding-to-wcf-service-block_10-cs
        private void radTreeView_LoadOnDemand(object sender, Telerik.Windows.RadRoutedEventArgs e)
        {
            RadTreeViewItem item = e.OriginalSource as RadTreeViewItem;
            Categories category = item.Item as Categories;
            if (category != null)
            {
                (this.Resources["DataSource"] as NorthwindDataSource).BeginLoadingProducts(category);
            }
            else
            {
                item.IsLoadOnDemandEnabled = false;
            }
        }
        // << radtreeview-populating-with-data-databinding-to-wcf-service-block_10-cs

    }
}