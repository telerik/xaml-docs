Imports Telerik.Windows.Controls
Imports System.ComponentModel.DataAnnotations
Imports System.Collections.Generic
Imports System.ComponentModel.DataAnnotations.Schema
Imports System.Data.Entity
Imports Telerik.Windows.Data
Imports System.Data.Entity.Infrastructure
Imports System.Collections.ObjectModel

Namespace WpfApplication.SamplesCS.EntityFrameworkDataSource
    Public Partial Class EntityframeworkMvvm
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radentityframeworkdatasource-entityframework-mvvm-example_1_defining_the_models_dbcontext_and_viewmodel-vb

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
            Public Sub New(connString As String)
                MyBase.New(connString)
            End Sub

            Public Property Customers As DbSet(Of Customer)
            Public Property Orders As DbSet(Of Order)
        End Class

        ' << radentityframeworkdatasource-entityframework-mvvm-example_1_defining_the_models_dbcontext_and_viewmodel-vb

        ' >> radentityframeworkdatasource-entityframework-mvvm-example_2_defining_the_viewmodel-vb

        Public Class ViewModel
            Inherits ViewModelBase
            Private entityCollectionViewField As QueryableEntityCollectionView(Of Customer)

            Private context As MyContext

            Public Sub New()
                ' You might need to update the connection string to suit the setup on your machine 
                context = New MyContext("Data Source=.\SQLEXPRESS;Initial Catalog=CustomerDB;Integrated security=true")
                SaveCommand = New DelegateCommand(AddressOf Save)

                AddData(context)
                EntityCollectionView = New QueryableEntityCollectionView(Of Customer)(CType(context, IObjectContextAdapter).ObjectContext, "Customers", New Collection(Of String)() From {
                    "Orders"
                })
            End Sub

            Public ReadOnly Property SaveCommand As DelegateCommand

            Public Property EntityCollectionView As QueryableEntityCollectionView(Of Customer)
                Get
                    Return entityCollectionViewField
                End Get
                Set(value As QueryableEntityCollectionView(Of Customer))
                    entityCollectionViewField = value
                    Me.OnPropertyChanged(Function() EntityCollectionView)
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
        ' << radentityframeworkdatasource-entityframework-mvvm-example_2_defining_the_viewmodel-vb
    End Class
    Friend Class MyEntityModel
        Inherits DbContext
    End Class
    Friend Class ViewModel

    End Class

End Namespace
