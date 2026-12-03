Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Collections.ObjectModel

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class PopulatingWithDataConfiguringTheDatabindings
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radgridview-populating-with-data-configuring-the-databindings-example_1_the_player_class-vb
        Public Class Player
            Inherits ViewModelBase
            Private nameField As String
            Private numberField As Integer

            Public Property Name As String
                Get
                    Return nameField
                End Get
                Set(value As String)
                    If Not Equals(value, nameField) Then
                        nameField = value
                        RaisePropertyChanged()
                    End If
                End Set
            End Property

            Public Property Number As Integer
                Get
                    Return numberField
                End Get
                Set(value As Integer)
                    If value <> numberField Then
                        numberField = value
                        RaisePropertyChanged()
                    End If
                End Set
            End Property
        End Class
        ' << radgridview-populating-with-data-configuring-the-databindings-example_1_the_player_class-vb

        ' >> radgridview-populating-with-data-configuring-the-databindings-example_2_create_an_observablecollection_in_the_viewmodel-vb
        Public Class MainWindowViewModel
            Inherits ViewModelBase
            Private playersField As ObservableCollection(Of Player)

            Public ReadOnly Property Players As ObservableCollection(Of Player)
                Get
                    If playersField Is Nothing Then
                        playersField = New ObservableCollection(Of Player)()
                        playersField.Add(New Player() With {
                            .Name = "Pepe Reina",
                            .Number = 25
                        })
                        playersField.Add(New Player() With {
                            .Name = "Jamie Carragher",
                            .Number = 23
                        })
                        playersField.Add(New Player() With {
                            .Name = "Steven Gerrard",
                            .Number = 8
                        })
                        playersField.Add(New Player() With {
                            .Name = "Fernando Torres",
                            .Number = 9
                        })
                    End If

                    Return playersField
                End Get
            End Property
        End Class
        ' << radgridview-populating-with-data-configuring-the-databindings-example_2_create_an_observablecollection_in_the_viewmodel-vb
    End Class
End Namespace
