Imports System.Windows
Imports System
Imports System.Linq
Imports System.Collections.ObjectModel
#If NETFRAMEWORK
using System.Data.Services.Client;
#Else
Imports Microsoft.OData.Client
#End If
Imports System.Collections.Generic

Namespace WpfApplication.SamplesCS.ComboBox
    Public Partial Class PopulatingWithDataBindingAdonet
        Inherits Window
        Private productsField As ObservableCollection(Of Products)

        Public Property Products As ObservableCollection(Of Products)
            Get
                Return productsField
            End Get
            Set(value As ObservableCollection(Of Products))
                productsField = value
            End Set
        End Property

        Public Sub New()
            Me.InitializeComponent()
            Dim products As List(Of Products) = New List(Of Products)()
            Dim northwindEntity As NorthwindEntities = New NorthwindEntities(New Uri("asd"))
            ' >> radcombobox-populating-with-data-binding-adonet-the_end_result_with_the_data_fetched_from_the_service-vb
            For Each p In northwindEntity.Products.Execute()
                Me.Products.Add(p)
            Next
            ' << radcombobox-populating-with-data-binding-adonet-the_end_result_with_the_data_fetched_from_the_service-vb

            ' >> radcombobox-populating-with-data-binding-adonet-the_end_result_with_the_data_fetched_from_the_service-vb
            northwindEntity.Products.BeginExecute(Sub(result) EntitiesLoaded(result, Me.Products), northwindEntity.Products)
            ' << radcombobox-populating-with-data-binding-adonet-the_end_result_with_the_data_fetched_from_the_service-vb
        End Sub

        ' >> radcombobox-populating-with-data-binding-adonet-block_2-vb
        Private dbContext As NorthwindEntities = New NorthwindEntities(New Uri("Enter your service address here"))
        ' << radcombobox-populating-with-data-binding-adonet-block_2-vb

        ' >> radcombobox-populating-with-data-binding-adonet-block_3-vb
        Private Sub BeginRequest()
            Dim query = dbContext.CreateQuery(Of Products)("Products")
            query.BeginExecute(New AsyncCallback(AddressOf RequestCompleted), query)
        End Sub

        Private Sub RequestCompleted(asyncResult As IAsyncResult)
            Dim query As DataServiceQuery(Of Products) = TryCast(asyncResult.AsyncState, DataServiceQuery(Of Products))
            Dim products = query.EndExecute(asyncResult).ToList()
            Me.radComboBox.ItemsSource = products
        End Sub
        ' << radcombobox-populating-with-data-binding-adonet-block_3-vb

        Private Sub UseProductsExecute()
            ' >> radcombobox-populating-with-data-binding-adonet-block_4-vb
            Me.radComboBox.ItemsSource = dbContext.Products.Execute()
            ' << radcombobox-populating-with-data-binding-adonet-block_4-vb
        End Sub

#If False
        // >> radcombobox-populating-with-data-binding-adonet-the_end_result_with_the_data_fetched_from_the_service-cs
        public class NorthwindDataSource
        {
        }
        // << radcombobox-populating-with-data-binding-adonet-the_end_result_with_the_data_fetched_from_the_service-cs
#End If





        ' >> radcombobox-populating-with-data-binding-adonet-the_end_result_with_the_data_fetched_from_the_service-vb
        Private Shared Sub EntitiesLoaded(Of T)(result As IAsyncResult, entities As Collection(Of T))
            Dim query As DataServiceQuery(Of T) = TryCast(result.AsyncState, DataServiceQuery(Of T))
            For Each entity In query.EndExecute(result)
                entities.Add(entity)
            Next
        End Sub
        ' << radcombobox-populating-with-data-binding-adonet-the_end_result_with_the_data_fetched_from_the_service-vb


    End Class
    ' >> radcombobox-populating-with-data-binding-adonet-the_end_result_with_the_data_fetched_from_the_service-vb
    Public Class NorthwindDataSource
        Private Shared northwindEntity As NorthwindEntities

        Public Sub New()
            northwindEntity = New NorthwindEntities(New Uri("Enter your service address here"))
            Products = New ObservableCollection(Of Products)()
        End Sub

        Public Property Products As ObservableCollection(Of Products)
    End Class
    ' << radcombobox-populating-with-data-binding-adonet-the_end_result_with_the_data_fetched_from_the_service-vb
End Namespace
