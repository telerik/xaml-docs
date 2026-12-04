using Telerik.Windows.Controls;
using System.Windows;
using System;

namespace WpfApplication.SamplesCS.DataServiceDataSource
{
    public partial class GettingStartedCreatingTheClientApplication : Window
    {
        public GettingStartedCreatingTheClientApplication()
        {
            this.InitializeComponent();
        }
    }
}

namespace WpfApplication.SamplesCS.DataServiceDataSource.GettingStartedCreatingTheClientApplicationNS1
{
    public class NorthwindEntities : global::System.Data.Services.Client.DataServiceContext
    {
        public NorthwindEntities(Uri serviceUri) : base(serviceUri) { }
    }

    // >> raddataservicedatasource-getting-started-creating-the-client-application-example_1_defining_the_context-cs

    public class MyNorthwindContext : NorthwindEntities
    {
        public MyNorthwindContext() : base(new Uri("http://services.odata.org/Northwind/Northwind.svc", UriKind.Absolute)) { }
    }
    // << raddataservicedatasource-getting-started-creating-the-client-application-example_1_defining_the_context-cs
}

namespace WpfApplication.SamplesCS.DataServiceDataSource.GettingStartedCreatingTheClientApplicationNS2
{
    public class NorthwindEntities : global::System.Data.Services.Client.DataServiceContext
    {
        public NorthwindEntities(Uri serviceUri) : base(serviceUri) { }
    }

    // >> raddataservicedatasource-getting-started-creating-the-client-application-example_1_defining_the_context-cs

    public class MyNorthwindContext : NorthwindEntities
    {
        public MyNorthwindContext() : base(new Uri("http://services.odata.org/Northwind/Northwind.svc", UriKind.Absolute)) { }
    }
    // << raddataservicedatasource-getting-started-creating-the-client-application-example_1_defining_the_context-cs
}
