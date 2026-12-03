Imports System.Collections.ObjectModel
Imports System.Windows
Imports Telerik.Windows.Controls

Namespace WpfApplication.SamplesCS.AutoCompleteBox
    Public Partial Class MainWindow
        Inherits Window
        Private AutoCompleteField As RadAutoCompleteBox = New RadAutoCompleteBox()
        ' >> radautocompletebox-getting-started-example_1_creating_a_radautocompletebox_in_code_behind-vb
        Private autoCompleteBox As RadAutoCompleteBox = New RadAutoCompleteBox()
        ' << radautocompletebox-getting-started-example_1_creating_a_radautocompletebox_in_code_behind-vb

        ' >> radautocompletebox-getting-started-example_2_set_radautocompletebox_s_itemssource-vb
        Public Sub New()
            Me.InitializeComponent()
            Dim countries = New ObservableCollection(Of Country)() From {
    New Country() With {
    .Name = "Australia",
    .Capital = "Canberra"
},
    New Country() With {
    .Name = "Bulgaria",
    .Capital = "Sofia"
},
    New Country() With {
    .Name = "Canada",
    .Capital = "Ottawa"
},
    New Country() With {
    .Name = "Denmark",
    .Capital = "Copenhagen"
},
    New Country() With {
    .Name = "France",
    .Capital = "Paris"
},
    New Country() With {
    .Name = "Germany",
    .Capital = "Berlin"
},
    New Country() With {
    .Name = "India",
    .Capital = "New Delhi"
},
    New Country() With {
    .Name = "Italy",
    .Capital = "Rome"
},
    New Country() With {
    .Name = "Norway",
    .Capital = "Oslo"
},
    New Country() With {
    .Name = "Russia",
    .Capital = "Moscow"
},
    New Country() With {
    .Name = "Spain ",
    .Capital = "Madrid"
},
    New Country() With {
    .Name = "United Kingdom",
    .Capital = "London"
},
    New Country() With {
    .Name = "United States",
    .Capital = "Washington, D.C."
}
}

            AutoCompleteField.ItemsSource = countries
        End Sub


        ' << radautocompletebox-getting-started-example_2_set_radautocompletebox_s_itemssource-vb

        Private Class Country
            Public Sub New()
            End Sub

            Public Property Name As String
            Public Property Capital As String
        End Class
    End Class
End Namespace
