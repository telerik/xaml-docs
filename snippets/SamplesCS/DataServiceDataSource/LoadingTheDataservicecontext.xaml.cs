using Telerik.Windows.Controls;
using System.Windows;
using System;

namespace WpfApplication.SamplesCS.DataServiceDataSource
{
    public partial class LoadingTheDataservicecontext : Window
    {
        private RadDataServiceDataSource radDataServiceDataSource = new RadDataServiceDataSource();

        public LoadingTheDataservicecontext()
        {
            this.InitializeComponent();
        }

        private void Block2()
        {
            // >> raddataservicedatasource-loading-the-dataservicecontext-block_2-cs

            Uri serviceUri = new Uri("http://services.odata.org/Northwind/Northwind.svc", UriKind.Absolute);
            NorthwindEntities northwindContext = new NorthwindEntities(serviceUri);
            this.radDataServiceDataSource.DataServiceContext = northwindContext;
            // << raddataservicedatasource-loading-the-dataservicecontext-block_2-cs
        }
    }

#if NETFRAMEWORK
    // >> raddataservicedatasource-loading-the-dataservicecontext-block_1-cs
    public partial class NorthwindEntities : global::System.Data.Services.Client.DataServiceContext
    // << raddataservicedatasource-loading-the-dataservicecontext-block_1-cs
#else
    public partial class NorthwindEntities : Microsoft.OData.Client.DataServiceContext
#endif
    {
        public NorthwindEntities(Uri serviceUri) : base(serviceUri) { }

#if NETFRAMEWORK
        public static implicit operator Microsoft.OData.Client.DataServiceContext(NorthwindEntities entities)
        {
            return null;
        }
#endif
    }

    // >> raddataservicedatasource-loading-the-dataservicecontext-block_3-cs

    public class MyNorthwindContext : NorthwindEntities
    {
        public MyNorthwindContext() : base(new Uri("http://services.odata.org/Northwind/Northwind.svc", UriKind.Absolute)) { }
    }
    // << raddataservicedatasource-loading-the-dataservicecontext-block_3-cs
}