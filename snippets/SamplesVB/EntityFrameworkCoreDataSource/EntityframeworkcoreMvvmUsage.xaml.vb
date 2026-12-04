Imports Microsoft.EntityFrameworkCore
Imports System.Collections.Generic
Imports System.Collections.ObjectModel
Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel.DataAnnotations.Schema
Imports System.Windows
Imports Telerik.Windows.Controls
Imports WpfApplication.SamplesCS.EntityFrameworkCoreDataSource.EntityframeworkcoreMvvmUsage

Namespace WpfApplication.SamplesCS.EntityFrameworkCoreDataSource
    Public Partial Class EntityframeworkcoreMvvmUsage
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radentityframeworkcoredatasource-entityframeworkcore-mvvm-usage-example_1_defining_the_models_and_dbcontext-vb

        Public Class Customer
            <Key>
            <DatabaseGenerated(DatabaseGeneratedOption.Identity)>
            Public Property CustomerId As Integer
            Public Property FirstName As String
            Public Property LastName As String
            Public Overridable Property Orders As List(Of Order)
        End Class

        Public Class Order
            <Key>
            <DatabaseGenerated(DatabaseGeneratedOption.Identity)>
            Public Property Id As Integer
            Public Property [Date] As Date

            Public Property CustomerId As Integer

            <ForeignKey("CustomerId")>
            Public Overridable Property Customer As Customer
        End Class

        Public Class MyContext
            Inherits DbContext

            Protected Overrides Sub OnConfiguring(optionsBuilder As DbContextOptionsBuilder)
                ' You might need to update the connection string to suit the setup on your machine
                ' optionsBuilder.UseSqlServer(@"Data Source=.\SQLEXPRESS;Initial Catalog=CustomerDB;Integrated security=true");
            End Sub

            Public Property Customers As DbSet(Of Customer)
            Public Property Orders As DbSet(Of Order)
        End Class
        ' << radentityframeworkcoredatasource-entityframeworkcore-mvvm-usage-example_1_defining_the_models_and_dbcontext-vb


    End Class

    ' >> radentityframeworkcoredatasource-entityframeworkcore-mvvm-usage-example_2_defining_the_viewmodel-vb

    Public Class ViewModel
        Inherits ViewModelBase
        Private entityCollectionViewField As QueryableEntityCoreCollectionView(Of Customer)

        Private context As MyContext

        Public Sub New()
            context = New MyContext()
            SaveCommand = New DelegateCommand(AddressOf Save)

            AddData(context)
            EntityCollectionView = New QueryableEntityCoreCollectionView(Of Customer)(context, context.Customers, New Collection(Of String)() From {
                "Orders"
            })
        End Sub

        Public ReadOnly Property SaveCommand As DelegateCommand

        Public Property EntityCollectionView As QueryableEntityCoreCollectionView(Of Customer)
            Get
                Return entityCollectionViewField
            End Get
            Set(value As QueryableEntityCoreCollectionView(Of Customer))
                entityCollectionViewField = value
                OnPropertyChanged(Function() EntityCollectionView)
            End Set
        End Property

        Private Sub AddData(context As MyContext)
            For i = 1 To 25
                Dim customer = New Customer() With {
                    .FirstName = "First Name " & i.ToString(),
                    .LastName = "Last Name" & i.ToString()
                }

                For j = 1 To 10
                    Dim order = New Order() With {
                        .CustomerId = i,
                        .Customer = customer,
                        .[Date] = Date.Today.AddDays(-j)
                    }
                    context.Orders.Add(order)
                Next
                context.Customers.Add(customer)
            Next

            context.SaveChanges()
        End Sub

        Public Sub Save(obj As Object)
            context.SaveChanges()
        End Sub
    End Class
    ' << radentityframeworkcoredatasource-entityframeworkcore-mvvm-usage-example_2_defining_the_viewmodel-vb
    Public Class QueryableEntityCoreCollectionView(Of T As Class)
        Inherits ObservableCollection(Of T)
        Public Sub New(context As MyContext, customers As DbSet(Of T), includes As Collection(Of String))
            Dim query = customers.AsQueryable()
            For Each include In includes
                query = query.Include(include)
            Next
            For Each customer In query
                Add(customer)
            Next
        End Sub
    End Class


End Namespace
