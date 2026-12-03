Imports System
Imports System.Collections
Imports System.Collections.Generic
Imports System.ComponentModel
Imports System.Linq
Imports System.Windows
Imports System.Windows.Data
Imports System.Windows.Markup
Imports Telerik.Windows.Controls
Imports Telerik.Windows.Controls.GridView

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class ColumnsHowToUseRadcontextmenuMvvm
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Public Class ViewModel


            Private _SortAscendingCommand As Telerik.Windows.Controls.DelegateCommand, _SortDescendingCommand As Telerik.Windows.Controls.DelegateCommand, _ClearSortCommand As Telerik.Windows.Controls.DelegateCommand, _GroupbyCommand As Telerik.Windows.Controls.DelegateCommand, _UngroupCommand As Telerik.Windows.Controls.DelegateCommand, _Items As System.Collections.IEnumerable
            ' >> radgridview-columns-how-to-use-radcontextmenu-mvvm-block_6-vb
            Public Sub New()
                Items = LoadData()

                SortAscendingCommand = New DelegateCommand(AddressOf OnSortAscending, AddressOf CanSortAscending)
                SortDescendingCommand = New DelegateCommand(AddressOf OnSortDescending, AddressOf CanSortDescending)
                ClearSortCommand = New DelegateCommand(AddressOf OnClearSort, AddressOf CanClearSort)
                GroupbyCommand = New DelegateCommand(AddressOf OnGroupby, AddressOf CanGroupby)
                UngroupCommand = New DelegateCommand(AddressOf OnUngroup, AddressOf CanUngroup)
            End Sub

            Public Property SortAscendingCommand As DelegateCommand
                Get
                    Return _SortAscendingCommand
                End Get
                Private Set(value As DelegateCommand)
                    _SortAscendingCommand = value
                End Set
            End Property

            Public Property SortDescendingCommand As DelegateCommand
                Get
                    Return _SortDescendingCommand
                End Get
                Private Set(value As DelegateCommand)
                    _SortDescendingCommand = value
                End Set
            End Property

            Public Property ClearSortCommand As DelegateCommand
                Get
                    Return _ClearSortCommand
                End Get
                Private Set(value As DelegateCommand)
                    _ClearSortCommand = value
                End Set
            End Property

            Public Property GroupbyCommand As DelegateCommand
                Get
                    Return _GroupbyCommand
                End Get
                Private Set(value As DelegateCommand)
                    _GroupbyCommand = value
                End Set
            End Property

            Public Property UngroupCommand As DelegateCommand
                Get
                    Return _UngroupCommand
                End Get
                Private Set(value As DelegateCommand)
                    _UngroupCommand = value
                End Set
            End Property

            Public Property Items As IEnumerable
                Get
                    Return _Items
                End Get
                Private Set(value As IEnumerable)
                    _Items = value
                End Set
            End Property

            Private Shared Sub Sort(cell As GridViewHeaderCell, sortDirection As ListSortDirection)
                Dim grid As RadGridView = TryCast(cell.Column.DataControl, RadGridView)
                Dim sd As ColumnSortDescriptor = (From d In grid.SortDescriptors.OfType(Of ColumnSortDescriptor)() Where Equals(d.Column, cell.Column) Select d).FirstOrDefault()

                If sd IsNot Nothing Then
                    grid.SortDescriptors.Remove(sd)
                End If

                Dim newDescriptor As ColumnSortDescriptor = New ColumnSortDescriptor()
                newDescriptor.Column = cell.Column
                newDescriptor.SortDirection = sortDirection

                grid.SortDescriptors.Add(newDescriptor)
            End Sub

            Private Sub OnSortAscending(parameter As Object)
                Dim cell As GridViewHeaderCell = TryCast(parameter, GridViewHeaderCell)
                If cell IsNot Nothing AndAlso cell.Column IsNot Nothing AndAlso cell.Column.DataControl IsNot Nothing AndAlso cell.Column.SortingState <> SortingState.Ascending Then
                    Sort(cell, ListSortDirection.Ascending)
                End If
            End Sub

            Private Function CanSortAscending(parameter As Object) As Boolean
                Dim cell As GridViewHeaderCell = TryCast(parameter, GridViewHeaderCell)
                If cell IsNot Nothing AndAlso cell.Column IsNot Nothing AndAlso cell.Column.CanSort() AndAlso cell.Column.DataControl IsNot Nothing AndAlso cell.Column.SortingState <> SortingState.Ascending Then
                    Return True
                End If

                Return False
            End Function

            Private Sub OnSortDescending(parameter As Object)
                Dim cell As GridViewHeaderCell = TryCast(parameter, GridViewHeaderCell)
                If cell IsNot Nothing AndAlso cell.Column IsNot Nothing AndAlso cell.Column.CanSort() AndAlso cell.Column.DataControl IsNot Nothing AndAlso cell.Column.SortingState <> SortingState.Descending Then
                    Sort(cell, ListSortDirection.Descending)
                End If
            End Sub

            Private Function CanSortDescending(parameter As Object) As Boolean
                Dim cell As GridViewHeaderCell = TryCast(parameter, GridViewHeaderCell)
                If cell IsNot Nothing AndAlso cell.Column IsNot Nothing AndAlso cell.Column.CanSort() AndAlso cell.Column.DataControl IsNot Nothing AndAlso cell.Column.SortingState <> SortingState.Descending Then
                    Return True
                End If

                Return False
            End Function

            Private Sub OnClearSort(parameter As Object)
                Dim cell As GridViewHeaderCell = TryCast(parameter, GridViewHeaderCell)
                If cell IsNot Nothing AndAlso cell.Column IsNot Nothing AndAlso cell.Column.CanSort() AndAlso cell.Column.DataControl IsNot Nothing AndAlso cell.Column.SortingState <> SortingState.None Then
                    Dim grid As RadGridView = TryCast(cell.Column.DataControl, RadGridView)
                    Dim sd As ColumnSortDescriptor = (From d In grid.SortDescriptors.OfType(Of ColumnSortDescriptor)() Where Equals(d.Column, cell.Column) Select d).FirstOrDefault()

                    If sd IsNot Nothing Then
                        grid.SortDescriptors.Remove(sd)
                    End If
                End If
            End Sub

            Private Function CanClearSort(parameter As Object) As Boolean
                Dim cell As GridViewHeaderCell = TryCast(parameter, GridViewHeaderCell)
                If cell IsNot Nothing AndAlso cell.Column IsNot Nothing AndAlso cell.Column.CanSort() AndAlso cell.Column.DataControl IsNot Nothing AndAlso cell.Column.SortingState <> SortingState.None Then
                    Return True
                End If

                Return False
            End Function

            Private Sub OnGroupby(parameter As Object)
                Dim cell As GridViewHeaderCell = TryCast(parameter, GridViewHeaderCell)
                If cell IsNot Nothing AndAlso cell.Column IsNot Nothing AndAlso cell.Column.DataControl IsNot Nothing AndAlso cell.Column.CanGroup() Then
                    Dim grid As RadGridView = TryCast(cell.Column.DataControl, RadGridView)

                    Dim gd As ColumnGroupDescriptor = (From d In grid.GroupDescriptors.OfType(Of ColumnGroupDescriptor)() Where Equals(d.Column, cell.Column) Select d).FirstOrDefault()

                    If gd Is Nothing Then
                        Dim newDescriptor As ColumnGroupDescriptor = New ColumnGroupDescriptor()
                        newDescriptor.Column = cell.Column
                        newDescriptor.SortDirection = ListSortDirection.Ascending
                        grid.GroupDescriptors.Add(newDescriptor)
                    End If
                End If
            End Sub

            Private Function CanGroupby(parameter As Object) As Boolean
                Dim cell As GridViewHeaderCell = TryCast(parameter, GridViewHeaderCell)
                If cell IsNot Nothing AndAlso cell.Column IsNot Nothing AndAlso cell.Column.DataControl IsNot Nothing AndAlso cell.Column.CanGroup() Then
                    Dim grid As RadGridView = TryCast(cell.Column.DataControl, RadGridView)

                    Dim gd As ColumnGroupDescriptor = (From d In grid.GroupDescriptors.OfType(Of ColumnGroupDescriptor)() Where Equals(d.Column, cell.Column) Select d).FirstOrDefault()

                    If gd Is Nothing Then
                        Return True
                    End If
                End If

                Return False
            End Function

            Private Sub OnUngroup(parameter As Object)
                Dim cell As GridViewHeaderCell = TryCast(parameter, GridViewHeaderCell)
                If cell IsNot Nothing AndAlso cell.Column IsNot Nothing AndAlso cell.Column.DataControl IsNot Nothing AndAlso cell.Column.CanGroup() Then
                    Dim grid As RadGridView = TryCast(cell.Column.DataControl, RadGridView)

                    Dim gd As ColumnGroupDescriptor = (From d In grid.GroupDescriptors.OfType(Of ColumnGroupDescriptor)() Where Equals(d.Column, cell.Column) Select d).FirstOrDefault()

                    If gd IsNot Nothing Then
                        grid.GroupDescriptors.Remove(gd)
                    End If
                End If
            End Sub

            Private Function CanUngroup(parameter As Object) As Boolean
                Dim cell As GridViewHeaderCell = TryCast(parameter, GridViewHeaderCell)
                If cell IsNot Nothing AndAlso cell.Column IsNot Nothing AndAlso cell.Column.DataControl IsNot Nothing AndAlso cell.Column.CanGroup() Then
                    Dim grid As RadGridView = TryCast(cell.Column.DataControl, RadGridView)

                    Dim gd As ColumnGroupDescriptor = (From d In grid.GroupDescriptors.OfType(Of ColumnGroupDescriptor)() Where Equals(d.Column, cell.Column) Select d).FirstOrDefault()

                    If gd IsNot Nothing Then
                        Return True
                    End If
                End If

                Return False
            End Function

            Private Shared Function LoadData() As List(Of Order)
                ' return data
                Return New List(Of Order)()
            End Function
        End Class
        ' << radgridview-columns-how-to-use-radcontextmenu-mvvm-block_6-vb
        Public Class Order
        End Class
    End Class

    ' >> radgridview-columns-how-to-use-radcontextmenu-mvvm-block_4-vb
    <ContentProperty("ContextMenu")>
    Public Class RadContextMenuXamlHolder
        Implements INotifyPropertyChanged
        Private contextMenuField As RadContextMenu
        Public Event PropertyChanged As PropertyChangedEventHandler Implements INotifyPropertyChanged.PropertyChanged

        Public Property ContextMenu As RadContextMenu
            Get
                Return contextMenuField
            End Get
            Set(value As RadContextMenu)
                If contextMenuField IsNot value Then
                    contextMenuField = value
                    RaisePropertyChanged("ContextMenu")
                End If
            End Set
        End Property

        Private Sub RaisePropertyChanged(propertyName As String)
            RaiseEvent PropertyChanged(Me, New PropertyChangedEventArgs(propertyName))
        End Sub
    End Class
    ' << radgridview-columns-how-to-use-radcontextmenu-mvvm-block_4-vb

    ' >> radgridview-columns-how-to-use-radcontextmenu-mvvm-block_5-vb
    Public Class ObjectToStringConverter
        Implements IValueConverter
        Public Function Convert(value As Object, targetType As Type, parameter As Object, culture As CultureInfo) As Object Implements IValueConverter.Convert
            Return String.Format(System.Convert.ToString(parameter), value)
        End Function

        Public Function ConvertBack(value As Object, targetType As Type, parameter As Object, culture As CultureInfo) As Object Implements IValueConverter.ConvertBack
            Throw New NotImplementedException()
        End Function
    End Class
    ' << radgridview-columns-how-to-use-radcontextmenu-mvvm-block_5-vb
End Namespace
