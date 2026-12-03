Imports Telerik.Windows.Controls
Imports Telerik.Windows.Data

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class PopulatingWithDataPopulatingDatavirtualization
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()

            ' >> radgridview-populating-with-data-populating-datavirtualization-example_1_wrap_a_query_in_a_virtualqueryablecollectionview-vb
            Dim context = New NorthwindEntities()
            Dim query = context.Order_Details.OrderBy(Function(o) o.OrderID)
            Dim view = New VirtualQueryableCollectionView(query) With {
                .LoadSize = 10
            }
            DataContext = view
            ' << radgridview-populating-with-data-populating-datavirtualization-example_1_wrap_a_query_in_a_virtualqueryablecollectionview-vb
        End Sub

        Public Sub DummyMethod1()
            ' >> radgridview-populating-with-data-populating-datavirtualization-example_1_using_data_virtualization_with_wcf_ria_services-vb
            Dim context = New NorthwindDomainContext()
            Dim query = context.GetOrder_DetailsQuery().OrderBy(Function(o) o.OrderID)
            query.IncludeTotalCount = True
            Dim view = New VirtualQueryableCollectionView() With {
                .LoadSize = 10,
                .VirtualItemCount = 100
            }
            view.ItemsLoading += Sub(s, e)
                                     context.Load(Of Order_Detail)(query.Skip(e.StartIndex).Take(e.ItemCount)).Completed += Sub(sender, args)
                                                                                                                                Dim lo = CType(sender, LoadOperation)
                                                                                                                                If lo.TotalEntityCount <> -1 AndAlso lo.TotalEntityCount IsNot view.VirtualItemCount Then
                                                                                                                                    view.VirtualItemCount = lo.TotalEntityCount
                                                                                                                                End If
                                                                                                                                view.Load(e.StartIndex, lo.Entities)
                                                                                                                            End Sub
                                 End Sub
            DataContext = view
            ' << radgridview-populating-with-data-populating-datavirtualization-example_1_using_data_virtualization_with_wcf_ria_services-vb
        End Sub
    End Class
End Namespace
