Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Collections.ObjectModel
Imports System.Linq

Namespace WpfApplication.SamplesCS.TileView
    Public Partial Class FeaturesPositioning
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radtileview-features-positioning-block_2-vb
        Public Class CustomerAccount
            Inherits ViewModelBase
            Public Property Name As String
            Public Property City As String
            Public Property Balance As Decimal
            Public Property Description As String

            Private positionField As Integer

            Public Property Position As Integer
                Get
                    Return positionField
                End Get
                Set(value As Integer)
                    If positionField <> value Then
                        positionField = value
                        OnPropertyChanged("Position")
                    End If
                End Set
            End Property
        End Class

        Public Class BankViewModel
            Private LoremIpsumText As String = "Lorem ipsum dolor sit amet, consectetur adipiscing elit, sed do eiusmod tempor incididunt ut labore et dolore magna aliqua. Ut enim ad minim veniam, quis nostrud exercitation ullamco laboris nisi ut aliquip ex ea commodo consequat. "
            Public Property Customers As ObservableCollection(Of CustomerAccount)

            Public Sub New()
                Customers = New ObservableCollection(Of CustomerAccount)()
                AddCustomers()
                SetPositionAccordingToBalance()
            End Sub

            Public Sub AddCustomers()
                Customers.Add(New CustomerAccount() With {
    .Name = "Michael Johnson",
    .City = "New York",
    .Balance = 1200,
    .Description = LoremIpsumText
})
                Customers.Add(New CustomerAccount() With {
    .Name = "Alan Rickman",
    .City = "Boston",
    .Balance = 2500,
    .Description = LoremIpsumText
})
                Customers.Add(New CustomerAccount() With {
    .Name = "Jesse Hernandez",
    .City = "Miami",
    .Balance = 5600,
    .Description = LoremIpsumText
})
                Customers.Add(New CustomerAccount() With {
    .Name = "Mike Dunbar",
    .City = "Las Vegas",
    .Balance = 9000,
    .Description = LoremIpsumText
})
                Customers.Add(New CustomerAccount() With {
    .Name = "John Waldner",
    .City = "Chicago",
    .Balance = 5800,
    .Description = LoremIpsumText
})
                Customers.Add(New CustomerAccount() With {
    .Name = "Carla Archie",
    .City = "San Francisco",
    .Balance = 3600,
    .Description = LoremIpsumText
})
            End Sub

            Private Sub SetPositionAccordingToBalance()
                Dim count = 0
                Dim orderedCustomersByBalance = Customers.OrderByDescending(Function(c) c.Balance)

                For Each customer In orderedCustomersByBalance
                    customer.Position = Math.Min(System.Threading.Interlocked.Increment(count), count - 1)
                Next
            End Sub
        End Class
        ' << radtileview-features-positioning-block_2-vb

    End Class
End Namespace
