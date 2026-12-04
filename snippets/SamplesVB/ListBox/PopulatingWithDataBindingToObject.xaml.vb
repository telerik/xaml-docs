Imports System.Windows
Imports System.Collections.ObjectModel

Namespace WpfApplication.SamplesCS.ListBox
    Public Partial Class PopulatingWithDataBindingToObject
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub
    End Class

    Namespace PopulatingWithDataBindingToObjectNS
        ' >> radlistbox-populating-with-data-binding-to-object-block_2-vb
        Public Class Customer
            Public Property Name As String
            Public Property City As String
            Public Property Phone As String
            Public Sub New(name As String, city As String, phone As String)
                Me.Name = name
                Me.City = city
                Me.Phone = phone
            End Sub
        End Class
        ' << radlistbox-populating-with-data-binding-to-object-block_2-vb

        ' >> radlistbox-populating-with-data-binding-to-object-block_3-vb
        Public Class CustomerViewModel
            Public Property Customers As ObservableCollection(Of Customer)
            Public Sub New()
                Customers = New ObservableCollection(Of Customer)() From {
    New Customer("Maria Anders", "Berlin", "030-0074321"),
    New Customer("Lino Rodriguez", "Lisbon", "(1) 354-2534"),
    New Customer("Yoshi Tannamuri", "Vancouver", "(604) 555-3392"),
    New Customer("Renate Messner", "Frankfurt a.M.", "069-0245984"),
    New Customer("Paolo Accorti", "Torino", "011-4988260"),
    New Customer("Philip Cramer", "Brandenburg", "0555-09876")
}
            End Sub
        End Class
        ' << radlistbox-populating-with-data-binding-to-object-block_3-vb
    End Namespace
End Namespace
