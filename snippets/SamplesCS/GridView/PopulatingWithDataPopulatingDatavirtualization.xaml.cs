using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using Telerik.Windows.Controls;
using Telerik.Windows.Data;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class PopulatingWithDataPopulatingDatavirtualization : Window
    {
        public PopulatingWithDataPopulatingDatavirtualization()
        {
            this.InitializeComponent();

            // >> radgridview-populating-with-data-populating-datavirtualization-example_1_wrap_a_query_in_a_virtualqueryablecollectionview-cs
            var context = new NorthwindEntities();
            var query = context.Order_Details.OrderBy(o => o.OrderID);
            var view = new VirtualQueryableCollectionView(query) { LoadSize = 10 };
            DataContext = view;
            // << radgridview-populating-with-data-populating-datavirtualization-example_1_wrap_a_query_in_a_virtualqueryablecollectionview-cs
        }

        public void DummyMethod1()
        {
            // >> radgridview-populating-with-data-populating-datavirtualization-example_1_using_data_virtualization_with_wcf_ria_services-cs
            var context = new NorthwindDomainContext();
            var query = context.GetOrder_DetailsQuery().OrderBy(o => o.OrderID);
            query.IncludeTotalCount = true;
            var view = new VirtualQueryableCollectionView() { LoadSize = 10, VirtualItemCount = 100 };
            view.ItemsLoading += (s, e) =>
            {
                context.Load<Order_Detail>(query.Skip(e.StartIndex).Take(e.ItemCount)).Completed += (sender, args) =>
                {
                    var lo = (LoadOperation)sender;
                    if (lo.TotalEntityCount != -1 && lo.TotalEntityCount != view.VirtualItemCount)
                    {
                        view.VirtualItemCount = lo.TotalEntityCount;
                    }
                    view.Load(e.StartIndex, lo.Entities);
                };
            };
            DataContext = view;
            // << radgridview-populating-with-data-populating-datavirtualization-example_1_using_data_virtualization_with_wcf_ria_services-cs
        }
    }
}