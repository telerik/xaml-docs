Imports System.Collections.ObjectModel
Imports System.Windows
Imports Telerik.Windows.Controls

Namespace WpfApplication.SamplesCS.AutoCompleteBox
    Public Partial Class StylesAndTemplatesTextboxstyle
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radautocompletebox-styles-and-templates-textboxstyle-example_1_create_an_objects_class-vb
        Public Class Country
            Public Property Name As String
            Public Property Capital As String
        End Class
        ' << radautocompletebox-styles-and-templates-textboxstyle-example_1_create_an_objects_class-vb

        ' >> radautocompletebox-styles-and-templates-textboxstyle-example_2_create_the_viewmodel-vb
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
        ' << radautocompletebox-styles-and-templates-textboxstyle-example_2_create_the_viewmodel-vb
    End Class
End Namespace
