Imports System.Windows.Controls
Imports System.Collections.Generic

Namespace WpfApplication.SamplesCS.DataForm
    Public Partial Class LookupValuesSample
        Inherits UserControl
        Public Sub New()
            Me.InitializeComponent()
            SetItemsSource()
        End Sub

        Private Sub SetItemsSource()
            ' >> raddataform-how-to-raddatafor-edit-lookup-values-with-radcombobox-example_2_set_the_itemssource-vb
            Me.InitializeComponent()
            Dim persons As List(Of Person) = New List(Of Person)()
            ' A sample list of source objects for the RadDataForm. 
            persons.Add(New Person() With {
                .FirstName = "John",
                .LastName = "Smith",
                .CountryID = 1
            })
            persons.Add(New Person() With {
                .FirstName = "Angelo",
                .LastName = "Romano",
                .CountryID = 2
            })
            persons.Add(New Person() With {
                .FirstName = "Jean",
                .LastName = "Michel",
                .CountryID = 3
            })
            Me.RadDataForm1.ItemsSource = persons
            ' << raddataform-how-to-raddatafor-edit-lookup-values-with-radcombobox-example_2_set_the_itemssource-vb
        End Sub
    End Class
End Namespace
