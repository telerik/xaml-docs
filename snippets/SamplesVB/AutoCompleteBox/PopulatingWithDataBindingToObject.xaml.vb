Imports System.Collections.ObjectModel
Imports System.Windows

Namespace WpfApplication.SamplesCS.AutoCompleteBox
    Public Partial Class PopulatingWithDataBindingToObject
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radautocompletebox-populating-with-data-binding-to-object-block_2-vb
        Public Class Country
            Public Property Name As String
            Public Property Capital As String
        End Class
        ' << radautocompletebox-populating-with-data-binding-to-object-block_2-vb

        ' >> radautocompletebox-populating-with-data-binding-to-object-block_3-vb
        Public Class ViewModel
            Public Property Countries As ObservableCollection(Of Country)
            Public Sub New()
                Countries = New ObservableCollection(Of Country)() From {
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
            End Sub
        End Class
        ' << radautocompletebox-populating-with-data-binding-to-object-block_3-vb
    End Class
End Namespace
