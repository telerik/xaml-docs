Imports Telerik.Windows.Controls
Imports System.Windows
Imports System
Imports System.Collections.ObjectModel
Imports System.Collections.Generic
Imports System.Linq
Imports WpfApplication.SamplesCS.TreeView.PopulatingWithDataDatabindingToWcfServiceModel

Namespace WpfApplication.SamplesCS.TreeView.PopulatingWithDataDatabindingToWcfServiceModel
    Public Class Categories
        Public Property CategoryID As Integer
        Public Property Products As ObservableCollection(Of Products)
    End Class

    Public Class Products
        Public Property ProductName As String
        Public Property Categories As Categories
    End Class

    Public Class LoadCategoriesCompletedEventArgs
        Inherits EventArgs
    End Class

    Public Class LoadProductsByCategoryIdCompletedEventArgs
        Inherits EventArgs
        Public Property [Error] As Exception
        Public Property Result As IEnumerable(Of Products)
        Public Property UserState As Object
    End Class

    Public Class SampleWcfServiceClient
        Public Event LoadCategoriesCompleted As EventHandler(Of LoadCategoriesCompletedEventArgs)
        Public Sub LoadCategoriesAsync()
        End Sub
        Public Function LoadCategories() As IEnumerable(Of Categories)
            Return Nothing
        End Function

        Public Event LoadProductsByCategoryIdCompleted As EventHandler(Of LoadProductsByCategoryIdCompletedEventArgs)
        Public Sub LoadProductsByCategoryIdAsync(categoryId As Integer, userState As Object)
        End Sub
        Public Function LoadProductsByCategoryId(categoryId As Integer) As IEnumerable(Of Products)
            Return Nothing
        End Function

        Public Event LoadHierarchicalDataCompleted As EventHandler(Of LoadHierarchicalDataCompletedEventArgs)
        Public Sub LoadHierarchicalDataAsync()
        End Sub
    End Class

    Public Class LoadHierarchicalDataCompletedEventArgs
        Inherits EventArgs
        Public Property Result As IEnumerable(Of HowToBindWcfServiceLoadOnDemand.TableItem)
    End Class

    Public Class NorthwindEntities
        Public ReadOnly Property Products As IQueryable(Of Products)
            Get
                Return Nothing
            End Get
        End Property
    End Class

    Public Class OperationContractAttribute
        Inherits Attribute
    End Class
End Namespace

Namespace WpfApplication.SamplesCS.TreeView.PopulatingWithDataDatabindingToWcfServiceStage1

    ' >> radtreeview-populating-with-data-databinding-to-wcf-service-block_2-vb
    Public Class NorthwindDataSource
    End Class
    ' << radtreeview-populating-with-data-databinding-to-wcf-service-block_2-vb
End Namespace

Namespace WpfApplication.SamplesCS.TreeView.PopulatingWithDataDatabindingToWcfServiceStage2

    ' >> radtreeview-populating-with-data-databinding-to-wcf-service-block_3-vb
    Public Class NorthwindDataSource
        Private serviceClient As SampleWcfServiceClient
        Public Sub New()
            serviceClient = New SampleWcfServiceClient()
            Categories = New ObservableCollection(Of Categories)()
        End Sub
        Public Property Categories As ObservableCollection(Of Categories)
    End Class
    ' << radtreeview-populating-with-data-databinding-to-wcf-service-block_3-vb
End Namespace

Namespace WpfApplication.SamplesCS.TreeView.PopulatingWithDataDatabindingToWcfServiceStage3

    Public Class NorthwindDataSource
        Private serviceClient As SampleWcfServiceClient
        Public Property Categories As ObservableCollection(Of Categories)

        Private Sub serviceClient_LoadCategoriesCompleted(sender As Object, e As LoadCategoriesCompletedEventArgs)
        End Sub

        Private Sub WireUpLoadCategoriesAsync()
            ' >> radtreeview-populating-with-data-databinding-to-wcf-service-block_4-vb
            AddHandler serviceClient.LoadCategoriesCompleted, New EventHandler(Of LoadCategoriesCompletedEventArgs)(AddressOf serviceClient_LoadCategoriesCompleted)
            serviceClient.LoadCategoriesAsync()
            ' << radtreeview-populating-with-data-databinding-to-wcf-service-block_4-vb
        End Sub
    End Class
End Namespace

Namespace WpfApplication.SamplesCS.TreeView.PopulatingWithDataDatabindingToWcfServiceStage4

    Public Class NorthwindDataSource
        Private serviceClient As SampleWcfServiceClient
        Public Property Categories As ObservableCollection(Of Categories)

        Private Sub LoadCategoriesSynchronously()
            ' >> radtreeview-populating-with-data-databinding-to-wcf-service-block_5-vb
            For Each c In serviceClient.LoadCategories()
                Categories.Add(c)
            Next
            ' << radtreeview-populating-with-data-databinding-to-wcf-service-block_5-vb
        End Sub
    End Class
End Namespace

Namespace WpfApplication.SamplesCS.TreeView.PopulatingWithDataDatabindingToWcfServiceStage5

    Public Class NorthwindDataSource
        Private serviceClient As SampleWcfServiceClient

        ' >> radtreeview-populating-with-data-databinding-to-wcf-service-block_7-vb
        Public Sub BeginLoadingProducts(category As Categories)
            AddHandler serviceClient.LoadProductsByCategoryIdCompleted, New EventHandler(Of LoadProductsByCategoryIdCompletedEventArgs)(AddressOf serviceClient_LoadProductsByCategoryIdCompleted)
            serviceClient.LoadProductsByCategoryIdAsync(category.CategoryID, category)
        End Sub
        Private Sub serviceClient_LoadProductsByCategoryIdCompleted(sender As Object, e As LoadProductsByCategoryIdCompletedEventArgs)
            If e.Error Is Nothing AndAlso e.Result IsNot Nothing Then
                Dim currentCategory As Categories = TryCast(e.UserState, Categories)
                For Each p In e.Result
                    currentCategory.Products.Add(p)
                Next
            End If
        End Sub
        ' << radtreeview-populating-with-data-databinding-to-wcf-service-block_7-vb

        ' >> radtreeview-populating-with-data-databinding-to-wcf-service-block_8-vb
        Public Sub LoadProducts(category As Categories)
            category.Products = New ObservableCollection(Of Products)()
            For Each p In serviceClient.LoadProductsByCategoryId(category.CategoryID)
                category.Products.Add(p)
            Next
        End Sub
        ' << radtreeview-populating-with-data-databinding-to-wcf-service-block_8-vb
    End Class
End Namespace

Namespace WpfApplication.SamplesCS.TreeView.PopulatingWithDataDatabindingToWcfServiceStage6

    Public Class NorthwindService
        ' >> radtreeview-populating-with-data-databinding-to-wcf-service-block_9-vb
        <OperationContract>
        Public Function LoadProductsByCategoryId(categoryId As Integer) As List(Of Products)
            Dim ent As NorthwindEntities = New NorthwindEntities()
            Dim q = From p In ent.Products Where p.Categories.CategoryID = categoryId Order By p.ProductName Select p
            Return q.ToList()
        End Function
        ' << radtreeview-populating-with-data-databinding-to-wcf-service-block_9-vb
    End Class
End Namespace

Namespace WpfApplication.SamplesCS.TreeView

    Public Partial Class PopulatingWithDataDatabindingToWcfService
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radtreeview-populating-with-data-databinding-to-wcf-service-block_10-vb
        Private Sub radTreeView_LoadOnDemand(sender As Object, e As Telerik.Windows.RadRoutedEventArgs)
            Dim item As RadTreeViewItem = TryCast(e.OriginalSource, RadTreeViewItem)
            Dim category As Categories = TryCast(item.Item, Categories)
            If category IsNot Nothing Then
                TryCast(Resources("DataSource"), NorthwindDataSource).BeginLoadingProducts(category)
            Else
                item.IsLoadOnDemandEnabled = False
            End If
        End Sub
        ' << radtreeview-populating-with-data-databinding-to-wcf-service-block_10-vb

    End Class
End Namespace
