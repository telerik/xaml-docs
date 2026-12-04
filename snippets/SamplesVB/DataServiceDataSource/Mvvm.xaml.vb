Imports Telerik.Windows.Controls
Imports System.Windows
Imports Microsoft.OData.Client
Imports Telerik.Windows.Data

Namespace WpfApplication.SamplesCS.DataServiceDataSource
    Public Partial Class Mvvm
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub
    End Class
End Namespace

Namespace WpfApplication.SamplesCS.DataServiceDataSource.MvvmNS
    Public Class Order
        Implements ComponentModel.INotifyPropertyChanged
        Public Event PropertyChanged As ComponentModel.PropertyChangedEventHandler Implements ComponentModel.INotifyPropertyChanged.PropertyChanged
    End Class

    Public Class MyNorthwindContext
        Inherits DataServiceContext
        Public Sub New()
            MyBase.New(New Uri("http://services.odata.org/Northwind/Northwind.svc", UriKind.Absolute))
        End Sub

        Public ReadOnly Property Orders As DataServiceQuery(Of Order)
            Get
                Return CreateQuery(Of Order)("Orders")
            End Get
        End Property
    End Class

    ' >> raddataservicedatasource-mvvm-example_1_creating_the_viewmodel_class-vb

    Public Class MainViewModel
        Inherits ViewModelBase
        Private ordersContext As MyNorthwindContext
        Private ordersQuery As DataServiceQuery(Of Order)
        Private ordersViewField As QueryableDataServiceCollectionView(Of Order)

        Public Sub New()
            ordersContext = New MyNorthwindContext()
            ordersQuery = ordersContext.Orders
            ordersViewField = New QueryableDataServiceCollectionView(Of Order)(ordersContext, ordersQuery)
            ordersViewField.AutoLoad = True
        End Sub

        Public Property OrdersView As QueryableDataServiceCollectionView(Of Order)
            Get
                Return ordersViewField
            End Get
            Set(value As QueryableDataServiceCollectionView(Of Order))
                If ordersViewField IsNot value Then
                    ordersViewField = value
                    OnPropertyChanged("OrdersView")
                End If
            End Set
        End Property
    End Class
    ' << raddataservicedatasource-mvvm-example_1_creating_the_viewmodel_class-vb
End Namespace
