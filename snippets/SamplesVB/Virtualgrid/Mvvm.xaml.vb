Imports Telerik.Windows.Controls
Imports System.Windows
Imports System
Imports System.Collections
Imports System.Collections.Generic
Imports System.Collections.ObjectModel
Imports System.ComponentModel
Imports System.Linq
Imports Telerik.Windows.Controls.VirtualGrid

Namespace WpfApplication.SamplesCS.Virtualgrid
    Public Partial Class Mvvm
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub
    End Class

    ' >> radvirtualgrid-mvvm-block_1-vb
    Public Class Club
        Inherits ViewModelBase
        Private nameField As String
        Private establishedField As Date
        Private stadiumCapacityField As Integer
        Private primaryKeyField As Integer

        Public Property PrimaryKey As Integer
            Get
                Return primaryKeyField
            End Get
            Set(value As Integer)
                primaryKeyField = value
                OnPropertyChanged("PrimaryKey")
            End Set
        End Property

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

        Public Sub New()

        End Sub

        Public Sub New(name As String, established As Date, stadiumCapacity As Integer)
            nameField = name
            establishedField = established
            stadiumCapacityField = stadiumCapacity
        End Sub

        Public Shared Function GetClubs() As ObservableCollection(Of Club)
            Dim clubs As ObservableCollection(Of Club) = New ObservableCollection(Of Club)()
            Dim club As Club

            club = New Club("Liverpool", New DateTime(1892, 1, 1), 45362) With {
                .PrimaryKey = 1
            }
            clubs.Add(club)

            club = New Club("Manchester Utd.", New DateTime(1878, 1, 1), 76212) With {
                .PrimaryKey = 2
            }
            clubs.Add(club)

            club = New Club("Chelsea", New DateTime(1905, 1, 1), 42055) With {
                .PrimaryKey = 3
            }
            clubs.Add(club)

            club = New Club("Arsenal", New DateTime(1886, 1, 1), 60355) With {
                .PrimaryKey = 4
            }
            clubs.Add(club)

            Return clubs
        End Function
    End Class
    ' << radvirtualgrid-mvvm-block_1-vb

    ' >> radvirtualgrid-mvvm-block_2-vb
    Public Class MyDataProvider
        Inherits DataProvider
        Private selectedIndexes As List(Of Integer)
        Public Sub New(source As IEnumerable)
            MyBase.New(source)
            selectedIndexes = New List(Of Integer)()
        End Sub

        'At this state the SelectedIndexes are not cleared yet and can be persisted.
        Protected Overrides Sub SortDescriptorPrepared(e As SortedEventArgs)
            Dim selectedIndexes = ParentGrid.SelectedIndexes.ToList()
            If selectedIndexes.Count > 0 Then
                PersistSelection(selectedIndexes)
            End If
            MyBase.SortDescriptorPrepared(e)
        End Sub

        'Update the selection after the sorting is processed.
        Protected Overrides Sub OnSortingCompleted()
            MyBase.OnSortingCompleted()
            UpdateSelection(selectedIndexes)
        End Sub

        'Hide the primary key property
        Public Overrides ReadOnly Property ItemProperties As IList(Of ItemPropertyInfo)
            Get
                Return MyBase.ItemProperties.Skip(1).ToList()
            End Get
        End Property

        Protected Overrides Sub OnHeaderValueNeeded(e As HeaderValueEventArgs)
            If e.HeaderOrientation = VirtualGridOrientation.Horizontal Then
                Dim propertyIndex = GetPropertyIndex("Name")

                If e.Index = propertyIndex Then
                    e.Value = "Club Name"
                Else
                    MyBase.OnHeaderValueNeeded(e)
                End If
            End If
        End Sub

        Protected Overrides Sub OnEditorNeeded(args As EditorNeededEventArgs)
            Dim propertyIndex = GetPropertyIndex("Established")
            If args.ColumnIndex = propertyIndex Then
                Dim editor = New RadDateTimePicker()
                Dim item = TryCast(Source.GetItemAt(args.RowIndex), Club)

                args.Editor = editor
                editor.SelectedValue = item.Established
                args.EditorProperty = RadDateTimePicker.SelectedValueProperty
            Else
                MyBase.OnEditorNeeded(args)
            End If

        End Sub

        Protected Overrides Function IsColumnReadOnly(columnIndex As Integer) As Boolean
            Dim propertyIndex = GetPropertyIndex("Name")
            If columnIndex = propertyIndex Then
                Return True
            End If

            Return MyBase.IsColumnReadOnly(columnIndex)
        End Function

        ''' <summary>
        ''' Gets the index of a given property
        ''' </summary>
        ''' <paramname="propertyName">The property name</param>
        ''' <returns>The property index</returns>
        Private Function GetPropertyIndex(propertyName As String) As Integer
            Dim itemProperty As ItemPropertyInfo = ItemProperties.Where(Function(ip) Equals(ip.Name, propertyName)).FirstOrDefault()
            Dim index = ItemProperties.IndexOf(itemProperty)

            Return index
        End Function

        ''' <summary>
        ''' Persists the selected indexes
        ''' </summary>
        ''' <paramname="selectedIndexes"></param>
        Private Sub PersistSelection(selectedIndexes As IEnumerable(Of Integer))
            For Each index In selectedIndexes
                Me.selectedIndexes.Add(index)
            Next
        End Sub

        ''' <summary>
        ''' Adds the previously persisted indexes
        ''' </summary>
        ''' <paramname="selectedIndexes"></param>
        Private Sub UpdateSelection(selectedIndexes As IEnumerable(Of Integer))
            For Each index In selectedIndexes
                If Not ParentGrid.SelectedIndexes.Contains(index) Then
                    ParentGrid.ToggleIndexSelection(index)
                End If
            Next
        End Sub
    End Class
    ' << radvirtualgrid-mvvm-block_2-vb

    ' >> radvirtualgrid-mvvm-block_3-vb
    Public Class MyViewModel
        Inherits ViewModelBase
        Private dataProviderField As MyDataProvider

        Public ReadOnly Property DataProvider As MyDataProvider
            Get
                If dataProviderField Is Nothing Then
                    dataProviderField = New MyDataProvider(Club.GetClubs())
                End If

                Return dataProviderField
            End Get
        End Property
    End Class
    ' << radvirtualgrid-mvvm-block_3-vb
End Namespace
