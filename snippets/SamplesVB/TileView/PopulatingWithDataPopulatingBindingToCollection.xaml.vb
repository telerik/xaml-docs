Imports System.Windows
Imports System.Collections.ObjectModel

Namespace WpfApplication.SamplesCS.TileView
    Public Partial Class PopulatingWithDataPopulatingBindingToCollection
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
            ' >> radtileview-populating-with-data-populating-binding-to-collection-block_6-vb
            DataContext = New BankViewModel()
            ' << radtileview-populating-with-data-populating-binding-to-collection-block_6-vb
        End Sub
    End Class
    ' >> radtileview-populating-with-data-populating-binding-to-collection-block_2-vb
    Public Class CustomerAccount
        Public Property Name As String
        Public Property City As String
        Public Property Description As String
    End Class
    ' << radtileview-populating-with-data-populating-binding-to-collection-block_2-vb

    ' >> radtileview-populating-with-data-populating-binding-to-collection-block_4-vb
    Public Class BankViewModel
        Public Property Customers As ObservableCollection(Of CustomerAccount)

        Public Sub New()
            Customers = New ObservableCollection(Of CustomerAccount)()
            AddCustomers()
        End Sub

        Public Sub AddCustomers()
            Customers.Add(New CustomerAccount() With {
    .Name = "Michael Johnson",
    .City = "New York",
    .Description = "Lorem ipsum dolor sit amet ..."
})
            Customers.Add(New CustomerAccount() With {
    .Name = "Alan Rickman",
    .City = "Boston",
    .Description = "Lorem ipsum dolor sit amet ..."
})
        End Sub
    End Class
    ' << radtileview-populating-with-data-populating-binding-to-collection-block_4-vb
End Namespace
