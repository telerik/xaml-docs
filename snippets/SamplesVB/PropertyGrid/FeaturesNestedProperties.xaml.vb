Imports System
Imports System.Windows

Namespace WpfApplication.SamplesCS.PropertyGrid
    Public Partial Class FeaturesNestedProperties
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
            ' >> radpropertygrid-features-nested-properties-block_1-vb
            DataContext = New Order() With {
    .OrderDate = New DateTime(1996, 7, 5),
    .ShippedDate = New DateTime(1996, 8, 16),
    .ShipAddress = "Luisenstr. 48",
    .ShipCountry = "Germany",
    .ShipName = "Toms Spezialitaten",
    .ShipPostalCode = "44087",
                    .Employee = New Employee() With {
        .FirstName = "Nancy",
        .LastName = "Davolio",
        .Title = "Sales Representative",
        .HomePhone = "(206) 555-9857",
                            .Department = New Department() With {
            .Country = "USA",
            .ID = 1
        }
    }
}
            ' << radpropertygrid-features-nested-properties-block_1-vb
        End Sub

        Private Class Order
            Public Sub New()
            End Sub

            Public Property OrderDate As Date
            Public Property ShippedDate As Date
            Public Property ShipAddress As String
            Public Property ShipCountry As String
            Public Property ShipName As String
            Public Property ShipPostalCode As String
            Public Property Employee As Object
        End Class

        Private Class Employee
            Public Sub New()
            End Sub

            Public Property FirstName As String
            Public Property LastName As String
            Public Property Title As String
            Public Property HomePhone As String
            Public Property Department As Object
        End Class

        Private Class Department
            Public Sub New()
            End Sub

            Public Property Country As String
            Public Property ID As Integer
        End Class
    End Class
End Namespace
