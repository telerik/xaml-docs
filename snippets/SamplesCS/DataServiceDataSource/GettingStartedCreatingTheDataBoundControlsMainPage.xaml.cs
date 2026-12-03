using System.Windows.Controls;

namespace NorthwindExplorer
{
    public partial class MainPage : UserControl
    {
        public MainPage()
        {
            this.InitializeComponent();
        }
    }

#if NETFRAMEWORK
    public class MyNorthwindContext : global::System.Data.Services.Client.DataServiceContext
#else
    public class MyNorthwindContext : Microsoft.OData.Client.DataServiceContext
#endif
    {
        public MyNorthwindContext()
            : base(new System.Uri("http://services.odata.org/Northwind/Northwind.svc", System.UriKind.Absolute))
        {
        }
    }
}
