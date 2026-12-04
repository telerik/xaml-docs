using System;
#if NETFRAMEWORK
using System.Data.Services.Client;
#else
using Microsoft.OData.Client;
#endif

namespace WpfApplication.SamplesCS.ComboBox
{
    public class Products
    {
        public string ProductName { get; set; }

        public decimal UnitPrice { get; set; }
    }

    public class NorthwindEntities : DataServiceContext
    {
        public NorthwindEntities(Uri serviceRoot)
            : base(serviceRoot)
        {
        }



        public DataServiceQuery<Products> Products
        {
            get { return this.CreateQuery<Products>("Products"); }
        }
    }
}
