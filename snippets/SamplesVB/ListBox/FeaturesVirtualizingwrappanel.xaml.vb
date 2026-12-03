Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Collections.ObjectModel
Imports System.Windows.Data
Imports System.ComponentModel

Namespace WpfApplication.SamplesCS.ListBox
    Public Partial Class FeaturesVirtualizingwrappanel
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub
    End Class

    Namespace FeaturesVirtualizingwrappanelNS
        Public Class Customer
            Public Property Id As Integer
            Public Property Name As String
        End Class

        ' >> radlistbox-features-virtualizingwrappanel-block_1-vb
        Public Class ViewModel
            Inherits ViewModelBase
            Private customersField As ObservableCollection(Of Customer)
            Private collectionViewSource As CollectionViewSource = New CollectionViewSource()
            Private customersViewField As ICollectionView

            Public Sub New()
                Customers = New ObservableCollection(Of Customer)() From {
    New Customer With {
            .Id = 1,
            .Name = "Customer 1"
        },
    New Customer With {
            .Id = 2,
            .Name = "Customer 2"
        },
    New Customer With {
            .Id = 3,
            .Name = "Customer 3"
        },
    New Customer With {
            .Id = 4,
            .Name = "Customer 4"
        },
    New Customer With {
            .Id = 5,
            .Name = "Customer 5"
        }
}

                collectionViewSource.Source = Customers

                collectionViewSource.View.GroupDescriptions.Add(New PropertyGroupDescription("Name"))
                CustomersView = collectionViewSource.View
            End Sub

            Public Property Customers As ObservableCollection(Of Customer)
                Get
                    Return customersField
                End Get
                Set(value As ObservableCollection(Of Customer))
                    If customersField IsNot value Then
                        customersField = value
                        OnPropertyChanged(Function() Customers)
                    End If
                End Set
            End Property

            Public Property CustomersView As ICollectionView
                Get
                    Return customersViewField
                End Get
                Set(value As ICollectionView)
                    If customersViewField IsNot value Then
                        customersViewField = value
                        OnPropertyChanged(Function() CustomersView)
                    End If
                End Set
            End Property
        End Class
        ' << radlistbox-features-virtualizingwrappanel-block_1-vb
    End Namespace
End Namespace
