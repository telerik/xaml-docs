using Telerik.Windows.Controls;
using System.Windows;
using System;

namespace WpfApplication.SamplesCS.DataServiceDataSource
{
    public class Container : global::System.Data.Services.Client.DataServiceContext
    {
        public Container(Uri serviceRoot) : base(serviceRoot) { }
    }

    public partial class HowToConnectToWebApi : Window
    {
        public HowToConnectToWebApi()
        {
            this.InitializeComponent();
        }

        // >> raddataservicedatasource-how-to-connect-to-web-api-example_3_submit_changes_made_in_the_radgridview_control-cs
        private void RadGridView_RowEditEnded(object sender, Telerik.Windows.Controls.GridViewRowEditEndedEventArgs e)
        {
            productsDataSource.SubmitChanges();
        }

        private void RadGridView_Deleted(object sender, Telerik.Windows.Controls.GridViewDeletedEventArgs e)
        {
            productsDataSource.SubmitChanges();
        }
        // << raddataservicedatasource-how-to-connect-to-web-api-example_3_submit_changes_made_in_the_radgridview_control-cs
    }

    // >> raddataservicedatasource-how-to-connect-to-web-api-example_1_the_service_proxy_class-cs
    public class ODataContext : Container
    {
        public ODataContext()
            : base(new Uri("http://localhost:21900/odata", UriKind.Absolute))
        {

        }
    }
    // << raddataservicedatasource-how-to-connect-to-web-api-example_1_the_service_proxy_class-cs
}