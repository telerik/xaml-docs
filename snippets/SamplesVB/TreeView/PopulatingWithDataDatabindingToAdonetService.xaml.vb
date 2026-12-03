Imports Telerik.Windows.Controls
Imports System.Windows
Imports System
Imports System.Collections.ObjectModel
Imports System.Collections.Generic
Imports WpfApplication.SamplesCS.TreeView.PopulatingWithDataDatabindingToAdonetServiceModel

Namespace WpfApplication.SamplesCS.TreeView.PopulatingWithDataDatabindingToAdonetServiceModel
    Public Class NorthwindDataSource
        Friend Shared Sub BeginLoadingProducts(category As Categories)
            Throw New NotImplementedException()
        End Sub
    End Class
    Public Class Categories
        Public Property CategoryID As Integer
        Public Property Products As ObservableCollection(Of Products)
    End Class

    Public Class Products
        Public Property ProductName As String
    End Class

    Public Class DataServiceQuery(Of T)
        Public Function BeginExecute(callback As AsyncCallback, state As Object) As IAsyncResult
            Return Nothing
        End Function

        Public Function EndExecute(result As IAsyncResult) As IEnumerable(Of T)
            Return Nothing
        End Function

        Public Function Execute() As IEnumerable(Of T)
            Return Nothing
        End Function

        Public Function Expand(path As String) As DataServiceQuery(Of T)
            Return Me
        End Function
    End Class

    Public Class NorthwindEntities
        Public Sub New()
        End Sub

        Public Sub New(serviceRoot As Uri)
        End Sub

        Public ReadOnly Property Categories As DataServiceQuery(Of Categories)
            Get
                Return New DataServiceQuery(Of Categories)()
            End Get
        End Property

        Public Function CreateQuery(Of T)(entitySetName As String) As DataServiceQuery(Of T)
            Return New DataServiceQuery(Of T)()
        End Function
    End Class
End Namespace

Namespace WpfApplication.SamplesCS.TreeView.PopulatingWithDataDatabindingToAdonetServiceStage1

    ' >> radtreeview-populating-with-data-databinding-to-adonet-service-block_3-vb
    Public Class NorthwindDataSource
    End Class
    ' << radtreeview-populating-with-data-databinding-to-adonet-service-block_3-vb
End Namespace

Namespace WpfApplication.SamplesCS.TreeView.PopulatingWithDataDatabindingToAdonetServiceStage2

    Public Partial Class NorthwindDataSource
        ' >> radtreeview-populating-with-data-databinding-to-adonet-service-block_5-vb
        Private northwindEntity As NorthwindEntities

        Public Sub New()
            northwindEntity = New NorthwindEntities(New Uri("Enter your service address here"))
            Categories = New ObservableCollection(Of Categories)()
        End Sub

        Public Property Categories As ObservableCollection(Of Categories)
        ' << radtreeview-populating-with-data-databinding-to-adonet-service-block_5-vb
    End Class

    Public Partial Class NorthwindDataSource
        ' >> radtreeview-populating-with-data-databinding-to-adonet-service-block_11-vb
        Private Shared Sub EntitiesLoaded(Of T)(result As IAsyncResult, entities As Collection(Of T))
            Dim query As DataServiceQuery(Of T) = TryCast(result.AsyncState, DataServiceQuery(Of T))
            For Each entity In query.EndExecute(result)
                entities.Add(entity)
            Next
        End Sub
        ' << radtreeview-populating-with-data-databinding-to-adonet-service-block_11-vb

        Private Sub WireUpBeginExecute()
            ' >> radtreeview-populating-with-data-databinding-to-adonet-service-block_7-vb
            northwindEntity.Categories.BeginExecute(Sub(result) EntitiesLoaded(result, Categories), northwindEntity.Categories)
            ' << radtreeview-populating-with-data-databinding-to-adonet-service-block_7-vb
        End Sub
    End Class
End Namespace

Namespace WpfApplication.SamplesCS.TreeView.PopulatingWithDataDatabindingToAdonetServiceStage3

    Public Class NorthwindDataSource
        Private northwindEntity As NorthwindEntities
        Public Property Categories As ObservableCollection(Of Categories)

        Private Sub LoadCategoriesSynchronously()
            ' >> radtreeview-populating-with-data-databinding-to-adonet-service-block_9-vb
            For Each c In northwindEntity.Categories.Execute()
                Categories.Add(c)
            Next
            ' << radtreeview-populating-with-data-databinding-to-adonet-service-block_9-vb
        End Sub
    End Class
End Namespace

Namespace WpfApplication.SamplesCS.TreeView.PopulatingWithDataDatabindingToAdonetServiceStage5

    Public Class NorthwindDataSource
        Private Shared northwindEntity As NorthwindEntities

        ' >> radtreeview-populating-with-data-databinding-to-adonet-service-block_16-vb
        Public Shared Sub BeginLoadingProducts(category As Categories)
            Dim categoryProducts = northwindEntity.CreateQuery(Of Products)(String.Format("Categories({0})/Products", category.CategoryID)).Expand("Suppliers").Expand("Categories")
            categoryProducts.BeginExecute(Sub(result) EntitiesLoaded(result, category.Products), categoryProducts)
        End Sub
        ' << radtreeview-populating-with-data-databinding-to-adonet-service-block_16-vb

        ' >> radtreeview-populating-with-data-databinding-to-adonet-service-block_18-vb
        Public Shared Sub LoadProducts(category As Categories)
            Dim categoryProducts = northwindEntity.CreateQuery(Of Products)(String.Format("Categories({0})/Products", category.CategoryID)).Expand("Suppliers").Expand("Categories")
            category.Products = New ObservableCollection(Of Products)()
            For Each p In categoryProducts.Execute()
                category.Products.Add(p)
            Next
        End Sub
        ' << radtreeview-populating-with-data-databinding-to-adonet-service-block_18-vb

        Private Shared Sub EntitiesLoaded(Of T)(result As IAsyncResult, entities As Collection(Of T))
        End Sub
    End Class
End Namespace

Namespace WpfApplication.SamplesCS.TreeView

    Public Partial Class PopulatingWithDataDatabindingToAdonetService
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radtreeview-populating-with-data-databinding-to-adonet-service-block_20-vb
        Private Sub radTreeView_LoadOnDemand(sender As Object, e As Telerik.Windows.RadRoutedEventArgs)
            Dim item As RadTreeViewItem = TryCast(e.OriginalSource, RadTreeViewItem)
            Dim category As Categories = TryCast(item.Item, Categories)
            If category IsNot Nothing Then
                NorthwindDataSource.BeginLoadingProducts(category)
            Else
                item.IsLoadOnDemandEnabled = False
            End If
        End Sub
        ' << radtreeview-populating-with-data-databinding-to-adonet-service-block_20-vb

    End Class
End Namespace
