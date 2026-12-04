Imports Telerik.Windows.Controls
Imports System
Imports System.Collections.ObjectModel
Imports System.ComponentModel

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class GettingStartedGettingStarted2
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radgridview-getting-started-getting-started2-example_3_simple_business_class-vb
        Public Class Club
            Implements INotifyPropertyChanged
            Public Event PropertyChanged As PropertyChangedEventHandler Implements INotifyPropertyChanged.PropertyChanged

            Private nameField As String
            Private establishedField As Date
            Private stadiumCapacityField As Integer

            Public Property Name As String
                Get
                    Return nameField
                End Get
                Set(value As String)
                    If Not Equals(value, nameField) Then
                        nameField = value
                        OnPropertyChanged("Name")
                    End If
                End Set
            End Property

            Public Property Established As Date
                Get
                    Return establishedField
                End Get
                Set(value As Date)
                    If value <> establishedField Then
                        establishedField = value
                        OnPropertyChanged("Established")
                    End If
                End Set
            End Property

            Public Property StadiumCapacity As Integer
                Get
                    Return stadiumCapacityField
                End Get
                Set(value As Integer)
                    If value <> stadiumCapacityField Then
                        stadiumCapacityField = value
                        OnPropertyChanged("StadiumCapacity")
                    End If
                End Set
            End Property

            Public Sub New(name As String, established As Date, stadiumCapacity As Integer)
                nameField = name
                establishedField = established
                stadiumCapacityField = stadiumCapacity
            End Sub

            Protected Overridable Sub OnPropertyChanged(args As PropertyChangedEventArgs)
                Dim handler = PropertyChangedEvent
                If handler IsNot Nothing Then
                    handler(Me, args)
                End If
            End Sub

            Private Sub OnPropertyChanged(propertyName As String)
                OnPropertyChanged(New PropertyChangedEventArgs(propertyName))
            End Sub
        End Class
        ' << radgridview-getting-started-getting-started2-example_3_simple_business_class-vb

        ' >> radgridview-getting-started-getting-started2-example_4_view_model_containing_observablecollection_of_sample_data-vb
        Public Class MyViewModel
            Inherits ViewModelBase
            Private clubsField As ObservableCollection(Of Club)

            Public ReadOnly Property Clubs As ObservableCollection(Of Club)
                Get
                    If clubsField Is Nothing Then
                        clubsField = CreateClubs()
                    End If

                    Return clubsField
                End Get
            End Property

            Private Function CreateClubs() As ObservableCollection(Of Club)
                Dim clubs As ObservableCollection(Of Club) = New ObservableCollection(Of Club)()
                Dim club As Club

                club = New Club("Liverpool", New DateTime(1892, 1, 1), 45362)
                clubs.Add(club)

                club = New Club("Manchester Utd.", New DateTime(1878, 1, 1), 76212)
                clubs.Add(club)

                club = New Club("Chelsea", New DateTime(1905, 1, 1), 42055)
                clubs.Add(club)

                Return clubs
            End Function
        End Class
        ' << radgridview-getting-started-getting-started2-example_4_view_model_containing_observablecollection_of_sample_data-vb

        ' >> radgridview-getting-started-getting-started2-example_6_set_itemssource_in_code-vb
        Public Partial Class Window1
            Inherits Window
            Public Sub New()
                InitializeComponent()
                Me.gridView.ItemsSource = New MyViewModel().Clubs
            End Sub
        End Class
        ' << radgridview-getting-started-getting-started2-example_6_set_itemssource_in_code-vb
    End Class
End Namespace
