Imports System.Windows
Imports System
Imports System.Collections.ObjectModel

Namespace WpfApplication.SamplesCS.ComboBox
    Public Partial Class PopulatingWithDataBindingToWcf
        Inherits Window
        Private _Products As System.Collections.ObjectModel.ObservableCollection(Of WpfApplication.SamplesCS.ComboBox.Products)

        Public Property Products As ObservableCollection(Of Products)
            Get
                Return _Products
            End Get
            Protected Set(value As ObservableCollection(Of Products))
                _Products = value
            End Set
        End Property

        Public Sub New()
            Me.InitializeComponent()
            Products = New ObservableCollection(Of Products)()

            ' >> radcombobox-populating-with-data-binding-to-wcf-the_end_result_with_the_data_fetched_from_the_service-vb
            For Each p In serviceClient.GetProducts()
                Products.Add(p)
            Next
            ' << radcombobox-populating-with-data-binding-to-wcf-the_end_result_with_the_data_fetched_from_the_service-vb
        End Sub

        ' >> radcombobox-populating-with-data-binding-to-wcf-block_2-vb
        Private serviceClient As ComboBoxWcfServiceClient = New ComboBoxWcfServiceClient()
        ' << radcombobox-populating-with-data-binding-to-wcf-block_2-vb

#If False
        // >> radcombobox-populating-with-data-binding-to-wcf-block_3-cs
        private void BeginRequest()
        {
        	serviceClient.GetProductsCompleted += new EventHandler<GetProductsCompletedEventArgs>( serviceClient_GetProductsCompleted );
        	serviceClient.GetProductsAsync();
        }
        private void serviceClient_GetProductsCompleted( object sender, GetProductsCompletedEventArgs e )
        {
        	radComboBox.ItemsSource = e.Result;
        }
        // << radcombobox-populating-with-data-binding-to-wcf-block_3-cs
#End If

        ' >> radcombobox-populating-with-data-binding-to-wcf-block_4-vb
        Private Sub BeginRequest()
            Me.radComboBox.ItemsSource = serviceClient.GetProducts()
        End Sub
        ' << radcombobox-populating-with-data-binding-to-wcf-block_4-vb

#If False
        // >> radcombobox-populating-with-data-binding-to-wcf-the_end_result_with_the_data_fetched_from_the_service-cs
        public class NorthwindDataSource
        {
        }
        // << radcombobox-populating-with-data-binding-to-wcf-the_end_result_with_the_data_fetched_from_the_service-cs
#End If

        ' >> radcombobox-populating-with-data-binding-to-wcf-the_end_result_with_the_data_fetched_from_the_service-vb
        Public Class NorthwindDataSource

            Private _Products As System.Collections.ObjectModel.ObservableCollection(Of WpfApplication.SamplesCS.ComboBox.Products)
            Private serviceClient As ComboBoxWcfServiceClient

            Public Sub New()
                Products = New ObservableCollection(Of Products)()
                serviceClient = New ComboBoxWcfServiceClient()
            End Sub

            Public Property Products As ObservableCollection(Of Products)
                Get
                    Return _Products
                End Get
                Protected Set(value As ObservableCollection(Of Products))
                    _Products = value
                End Set
            End Property
        End Class
        ' << radcombobox-populating-with-data-binding-to-wcf-the_end_result_with_the_data_fetched_from_the_service-vb

        Private Sub SubscribeToGetProductsCompleted()
            ' >> radcombobox-populating-with-data-binding-to-wcf-the_end_result_with_the_data_fetched_from_the_service-vb
            AddHandler serviceClient.GetProductsCompleted, New EventHandler(Of GetProductsCompletedEventArgs)(AddressOf serviceClient_GetProductsCompleted)
            serviceClient.GetProductsAsync()
            ' << radcombobox-populating-with-data-binding-to-wcf-the_end_result_with_the_data_fetched_from_the_service-vb
        End Sub

        ' >> radcombobox-populating-with-data-binding-to-wcf-the_end_result_with_the_data_fetched_from_the_service-vb
        Private Sub serviceClient_GetProductsCompleted(sender As Object, e As GetProductsCompletedEventArgs)
            For Each p In e.Result
                Products.Add(p)
            Next
        End Sub
        ' << radcombobox-populating-with-data-binding-to-wcf-the_end_result_with_the_data_fetched_from_the_service-vb

    End Class
End Namespace
