Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Windows.Data
Imports System.Collections.Generic

Namespace WpfApplication.SamplesCS.DataForm
    Public Partial Class HowToRaddataforEditLookupValuesWithRadcombobox
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> raddataform-how-to-raddatafor-edit-lookup-values-with-radcombobox-example_4_handling_the_autogeneratingfield_event-vb
        Private Sub RadDataForm_AutoGeneratingField(sender As Object, e As Telerik.Windows.Controls.Data.DataForm.AutoGeneratingFieldEventArgs)
            If Equals(e.PropertyName, "CountryID") Then
                e.DataField = New DataFormComboBoxField() With {
    .ItemsSource = CountriesService.GetCountries(),
    .SelectedValuePath = "ID",
    .DisplayMemberPath = "Name",
    .DataMemberBinding = New Binding("CountryID") With {
        .Mode = BindingMode.TwoWay
    }
}
            End If
        End Sub
        ' << raddataform-how-to-raddatafor-edit-lookup-values-with-radcombobox-example_4_handling_the_autogeneratingfield_event-vb
    End Class

    ' >> raddataform-how-to-raddatafor-edit-lookup-values-with-radcombobox-example_1_creating_the_person_and_country_classes-vb
    Public Class Person
        Public Property FirstName As String
        Public Property LastName As String
        Public Property CountryID As Integer
    End Class
    Public Class Country
        Public Property ID As Integer
        Public Property Name As String
    End Class
    ' << raddataform-how-to-raddatafor-edit-lookup-values-with-radcombobox-example_1_creating_the_person_and_country_classes-vb

    ' >> raddataform-how-to-raddatafor-edit-lookup-values-with-radcombobox-example_3_creating_a_countriesservice_class_with_a_static_getcountries_method-vb
    Public Class CountriesService
        Public Shared Function GetCountries() As List(Of Country)
            Dim countries As List(Of Country) = New List(Of Country)()
            countries.Add(New Country() With {
                .ID = 1,
                .Name = "USA"
            })
            countries.Add(New Country() With {
                .ID = 2,
                .Name = "Italy"
            })
            countries.Add(New Country() With {
                .ID = 3,
                .Name = "France"
            })
            countries.Add(New Country() With {
                .ID = 4,
                .Name = "Canada"
            })
            Return countries
        End Function
    End Class
    ' << raddataform-how-to-raddatafor-edit-lookup-values-with-radcombobox-example_3_creating_a_countriesservice_class_with_a_static_getcountries_method-vb

    ' >> raddataform-how-to-raddatafor-edit-lookup-values-with-radcombobox-example_6_defining_the_countries_and_persons_collections_in_the_viewmodel-vb
    Public Class MyViewModel
        Private countriesField As List(Of Country)
        Private personsField As List(Of Person)
        Public ReadOnly Property Countries As List(Of Country)
            Get
                If countriesField Is Nothing Then
                    countriesField = CountriesService.GetCountries()
                End If
                Return countriesField
            End Get
        End Property
        Public ReadOnly Property Persons As List(Of Person)
            Get
                If personsField Is Nothing Then
                    Dim lPersons As List(Of Person) = New List(Of Person)()
                    lPersons.Add(New Person() With {
                        .FirstName = "John",
                        .LastName = "Smith",
                        .CountryID = 1
                    })
                    lPersons.Add(New Person() With {
                        .FirstName = "Angelo",
                        .LastName = "Romano",
                        .CountryID = 2
                    })
                    lPersons.Add(New Person() With {
                        .FirstName = "Jean",
                        .LastName = "Michel",
                        .CountryID = 3
                    })
                    personsField = lPersons
                End If
                Return personsField
            End Get
        End Property
    End Class
    ' << raddataform-how-to-raddatafor-edit-lookup-values-with-radcombobox-example_6_defining_the_countries_and_persons_collections_in_the_viewmodel-vb
End Namespace
