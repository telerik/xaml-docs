Imports System.Windows
Imports System
Imports System.Collections.ObjectModel
Imports Microsoft.OData.Client
Imports System.Linq

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class PopulatingWithDataLoadingDataFromAdonetServices
        Inherits Window
        Public Class Customer
        End Class

        Public Class NorthwindEntities
            Public Sub New()
            End Sub

            Public Sub New(serviceRoot As Uri)
            End Sub

            Public ReadOnly Property Customers As DataServiceQuery(Of Customer)
                Get
                    Return New DataServiceQuery(Of Customer)(Nothing, Nothing)
                End Get
            End Property

            Public Function CreateQuery(Of T)(entitySetName As String) As DataServiceQuery(Of T)
                Return New DataServiceQuery(Of T)(Nothing, Nothing)
            End Function
        End Class

        Public Sub New()
            Me.InitializeComponent()

            ' >> radgridview-populating-with-data-loading-data-from-adonet-services-block_5-vb
            Me.radGridView.ItemsSource = dbContext.Customers.Execute().ToList()
            ' << radgridview-populating-with-data-loading-data-from-adonet-services-block_5-vb
        End Sub

        ' >> radgridview-populating-with-data-loading-data-from-adonet-services-block_2-vb
        Private dbContext As NorthwindEntities = New NorthwindEntities(New Uri("GridViewDataService.svc", UriKind.Relative))
        ' << radgridview-populating-with-data-loading-data-from-adonet-services-block_2-vb

        ' >> radgridview-populating-with-data-loading-data-from-adonet-services-block_3-vb
        Private dbContext2 As NorthwindEntities = New NorthwindEntities(New Uri("Enter your service address here"))
        ' << radgridview-populating-with-data-loading-data-from-adonet-services-block_3-vb

        ' >> radgridview-populating-with-data-loading-data-from-adonet-services-block_4-vb
        Private Sub BeginRequest()
            Dim query = dbContext.CreateQuery(Of Customer)("Customers")
            query.BeginExecute(New AsyncCallback(AddressOf RequestCompleted), query)
        End Sub

        Private Sub RequestCompleted(asyncResult As IAsyncResult)
            Dim query As DataServiceQuery(Of Customer) = TryCast(asyncResult.AsyncState, DataServiceQuery(Of Customer))
            Dim customers = query.EndExecute(asyncResult).ToList()
            Me.radGridView.ItemsSource = customers
        End Sub
        ' << radgridview-populating-with-data-loading-data-from-adonet-services-block_4-vb    



        ' >> radgridview-populating-with-data-loading-data-from-adonet-services-block_7-vb
        Public Class NorthwindDataSource
            Private Shared northwindEntity As NorthwindEntities

            Public Sub New()
                northwindEntity = New NorthwindEntities(New Uri("GridViewDataService.svc", UriKind.Relative))
                Customers = New ObservableCollection(Of Customer)()
            End Sub

            Public Property Customers As ObservableCollection(Of Customer)
        End Class
        ' << radgridview-populating-with-data-loading-data-from-adonet-services-block_7-vb

        Public Property Customers As ObservableCollection(Of Customer)

        Public Sub DummyMethod()
            Dim northwindEntity = New NorthwindEntities()

            ' >> radgridview-populating-with-data-loading-data-from-adonet-services-block_9-vb
            northwindEntity.Customers.BeginExecute(Sub(result) EntitiesLoaded(result, Customers), northwindEntity.Customers)
            ' << radgridview-populating-with-data-loading-data-from-adonet-services-block_9-vb

            ' >> radgridview-populating-with-data-loading-data-from-adonet-services-block_10-vb
            For Each c In northwindEntity.Customers.Execute()
                Customers.Add(c)
            Next
            ' << radgridview-populating-with-data-loading-data-from-adonet-services-block_10-vb
        End Sub

        ' >> radgridview-populating-with-data-loading-data-from-adonet-services-block_11-vb
        Private Shared Sub EntitiesLoaded(Of T)(result As IAsyncResult, entities As Collection(Of T))
            Dim query As DataServiceQuery(Of T) = TryCast(result.AsyncState, DataServiceQuery(Of T))
            For Each entity In query.EndExecute(result)
                entities.Add(entity)
            Next
        End Sub
        ' << radgridview-populating-with-data-loading-data-from-adonet-services-block_11-vb
    End Class
End Namespace

Namespace PopulatingWithDataLoadingDataFromAdonetServices.DummyNamespace1
    ' >> radgridview-populating-with-data-loading-data-from-adonet-services-block_6-vb
    Public Class NorthwindDataSource
    End Class
    ' << radgridview-populating-with-data-loading-data-from-adonet-services-block_6-vb
End Namespace

Namespace PopulatingWithDataLoadingDataFromAdonetServices.DummyNamespace2
    Public Class Customer
    End Class

    Public Class NorthwindEntities
        Public Sub New()
        End Sub

        Public Sub New(serviceRoot As Uri)
        End Sub

        Public ReadOnly Property Customers As DataServiceQuery(Of Customer)
            Get
                Return New DataServiceQuery(Of Customer)(Nothing, Nothing)
            End Get
        End Property

        Public Function CreateQuery(Of T)(entitySetName As String) As DataServiceQuery(Of T)
            Return New DataServiceQuery(Of T)(Nothing, Nothing)
        End Function
    End Class

    ' >> radgridview-populating-with-data-loading-data-from-adonet-services-block_8-vb
    Public Class NorthwindDataSource
        Private Shared northwindEntity As NorthwindEntities

        Public Sub New()
            northwindEntity = New NorthwindEntities(New Uri("Enter your service address here"))
            Customers = New ObservableCollection(Of Customer)()
        End Sub

        Public Property Customers As ObservableCollection(Of Customer)
    End Class
    ' << radgridview-populating-with-data-loading-data-from-adonet-services-block_8-vb
End Namespace
