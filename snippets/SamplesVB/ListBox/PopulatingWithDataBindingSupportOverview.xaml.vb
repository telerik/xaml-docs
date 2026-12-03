Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Collections.ObjectModel

Namespace WpfApplication.SamplesCS.ListBox
    Public Partial Class PopulatingWithDataBindingSupportOverview
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub
    End Class

    ' >> radlistbox-populating-with-data-binding-support-overview-block_1-vb
    Public Class Country
        Public Property Name As String
        Public Property Capital As String
    End Class
    ' << radlistbox-populating-with-data-binding-support-overview-block_1-vb

    ' >> radlistbox-populating-with-data-binding-support-overview-block_2-vb
    Public Class MyViewModel
        Inherits ViewModelBase
        Private countriesField As ObservableCollection(Of Country)
        Public ReadOnly Property Countries As ObservableCollection(Of Country)
            Get
                If countriesField Is Nothing Then
                    countriesField = New ObservableCollection(Of Country)()
                    countriesField.Add(New Country() With {
                        .Name = "Australia",
                        .Capital = "Canberra"
                    })
                    countriesField.Add(New Country() With {
                        .Name = "Bulgaria",
                        .Capital = "Sofia"
                    })
                    countriesField.Add(New Country() With {
                        .Name = "Canada",
                        .Capital = "Ottawa"
                    })
                    countriesField.Add(New Country() With {
                        .Name = "Denmark",
                        .Capital = "Copenhagen"
                    })
                    countriesField.Add(New Country() With {
                        .Name = "France",
                        .Capital = "Paris"
                    })
                    countriesField.Add(New Country() With {
                        .Name = "Germany",
                        .Capital = "Berlin"
                    })
                    countriesField.Add(New Country() With {
                        .Name = "India",
                        .Capital = "New Delhi"
                    })
                    countriesField.Add(New Country() With {
                        .Name = "Italy",
                        .Capital = "Rome"
                    })
                    countriesField.Add(New Country() With {
                        .Name = "Norway",
                        .Capital = "Oslo"
                    })
                    countriesField.Add(New Country() With {
                        .Name = "Russia",
                        .Capital = "Moscow"
                    })
                    countriesField.Add(New Country() With {
                        .Name = "Spain",
                        .Capital = "Madrid"
                    })
                    countriesField.Add(New Country() With {
                        .Name = "United Kingdom",
                        .Capital = "London"
                    })
                    countriesField.Add(New Country() With {
                        .Name = "United States",
                        .Capital = "Washington, D.C."
                    })
                End If
                Return countriesField
            End Get
        End Property
    End Class
    ' << radlistbox-populating-with-data-binding-support-overview-block_2-vb
End Namespace
