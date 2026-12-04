Imports System
Imports System.Collections
Imports System.Collections.ObjectModel
Imports System.Windows
Imports WpfApplication.SamplesCS.TreeView.PopulatingWithDataDatabindingToWcfServiceModel

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class PopulatingWithDataLoadingDataFromWcfServices
        Inherits Window
        Public Property Customers As ObservableCollection(Of Global.PopulatingWithDataLoadingDataFromWcfServices.DummyNamespace.Customer)

        Public Sub New()
            Me.InitializeComponent()

            ' >> radgridview-populating-with-data-loading-data-from-wcf-services-block_4-vb
            Me.radGridView.ItemsSource = serviceClient.LoadCustomers()
            ' << radgridview-populating-with-data-loading-data-from-wcf-services-block_4-vb

            ' >> radgridview-populating-with-data-loading-data-from-wcf-services-block_8-vb
            serviceClient.LoadCustomersCompleted = DirectCast([Delegate].Combine(serviceClient.LoadCustomersCompleted, New EventHandler(Of LoadCustomersCompletedEventArgs)(AddressOf serviceClient_LoadCustomersCompleted)), EventHandler(Of LoadCustomersCompletedEventArgs))
            serviceClient.LoadCustomersAsync()
            ' << radgridview-populating-with-data-loading-data-from-wcf-services-block_8-vb

            ' >> radgridview-populating-with-data-loading-data-from-wcf-services-block_9-vb
            For Each c As Global.PopulatingWithDataLoadingDataFromWcfServices.DummyNamespace.Customer In serviceClient.LoadCustomers()
                Customers.Add(c)
            Next
            ' << radgridview-populating-with-data-loading-data-from-wcf-services-block_9-vb

        End Sub

        ' >> radgridview-populating-with-data-loading-data-from-wcf-services-block_2-vb
        Private serviceClient As WcfServiceClient = New WcfServiceClient()
        ' << radgridview-populating-with-data-loading-data-from-wcf-services-block_2-vb

        ' >> radgridview-populating-with-data-loading-data-from-wcf-services-block_3-vb
        Private Sub BeginRequest()
            serviceClient.LoadCustomersCompleted = DirectCast([Delegate].Combine(serviceClient.LoadCustomersCompleted, New EventHandler(Of LoadCustomersCompletedEventArgs)(AddressOf serviceClient_LoadCustomersCompleted)), EventHandler(Of LoadCustomersCompletedEventArgs))
            serviceClient.LoadCustomersAsync()
        End Sub

        Private Sub serviceClient_LoadCustomersCompleted(sender As Object, e As LoadCustomersCompletedEventArgs)
            Dim customers = e.Result
            Me.radGridView.ItemsSource = customers
        End Sub
        ' << radgridview-populating-with-data-loading-data-from-wcf-services-block_3-vb


        Private Sub serviceClient_LoadCustomersCompleted2(sender As Object, e As LoadCustomersCompletedEventArgs)
            ' >> radgridview-populating-with-data-loading-data-from-wcf-services-block_10-vb
            If Equals(e.Error, Nothing) AndAlso e.Result IsNot Nothing Then
                For Each c As Global.PopulatingWithDataLoadingDataFromWcfServices.DummyNamespace.Customer In e.Result
                    Customers.Add(c)
                Next
            End If
            ' << radgridview-populating-with-data-loading-data-from-wcf-services-block_10-vb
        End Sub
    End Class

    ' >> radgridview-populating-with-data-loading-data-from-wcf-services-block_5-vb
    Public Class NorthwindDataSource
    End Class
    ' << radgridview-populating-with-data-loading-data-from-wcf-services-block_5-vb

    Public Class LoadCustomersCompletedEventArgs
        Inherits EventArgs
        Public Property [Error] As String
        Public Property Result As IEnumerable
    End Class

    Public Class WcfServiceClient
        Private _LoadCustomersCompleted As System.EventHandler(Of WpfApplication.SamplesCS.GridView.LoadCustomersCompletedEventArgs)

        Public Property LoadCustomersCompleted As EventHandler(Of LoadCustomersCompletedEventArgs)
            Get
                Return _LoadCustomersCompleted
            End Get
            Friend Set(value As EventHandler(Of LoadCustomersCompletedEventArgs))
                _LoadCustomersCompleted = value
            End Set
        End Property

        Friend Function LoadCustomers() As IEnumerable
            Throw New NotImplementedException()
        End Function

        Friend Sub LoadCustomersAsync()
            Throw New NotImplementedException()
        End Sub
    End Class
End Namespace

Namespace PopulatingWithDataLoadingDataFromWcfServices.DummyNamespace
    ' >> radgridview-populating-with-data-loading-data-from-wcf-services-block_6-vb
    Public Class NorthwindDataSource
        Private serviceClient As SampleWcfServiceClient
        Public Sub New()
            serviceClient = New SampleWcfServiceClient()
            Customers = New ObservableCollection(Of Customer)()
        End Sub
        Public Property Customers As ObservableCollection(Of Customer)
    End Class
    ' << radgridview-populating-with-data-loading-data-from-wcf-services-block_6-vb

    Public Class Customer

    End Class
End Namespace
