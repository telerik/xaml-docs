Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Collections.Generic
Imports System.Linq
Imports Telerik.Windows.Data

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class SortingCustom
        Inherits Window
        Public Class Employee
            Public Property Id As String
        End Class

        Private radGridView As RadGridView

        Public Sub New()
            Me.InitializeComponent()
            ' >> radgridview-sorting-custom-block_1-vb
            AddHandler radGridView.Sorting, AddressOf radGridView_Sorting
            ' << radgridview-sorting-custom-block_1-vb

        End Sub

        ' >> radgridview-sorting-custom-block_2-vb
        Private Sub radGridView_Sorting(sender As Object, e As GridViewSortingEventArgs)
            'Gets the value of the ItemsSource property as IEnumerable.
            Dim employees As IEnumerable(Of Employee) = TryCast(e.DataControl.ItemsSource, IEnumerable(Of Employee))
            'Checks if the value of the collection is null.
            If employees Is Nothing Then
                e.Cancel = True
                Return
            End If
        End Sub
        ' << radgridview-sorting-custom-block_2-vb

        Private Sub radGridView_Sorting2(sender As Object, e As GridViewSortingEventArgs)
            ' >> radgridview-sorting-custom-block_3-vb
            'If the sorting state is none, sort the items ascending.
            If e.OldSortingState = SortingState.None Then
                e.NewSortingState = SortingState.Ascending
                'If the sorting state is ascending, sort the items descending.
            ElseIf e.OldSortingState = SortingState.Ascending Then
                'If the sorting state is descending, apply default sorting to the items.
                e.NewSortingState = SortingState.Descending
            Else
                e.NewSortingState = SortingState.None
            End If
        End Sub
        ' << radgridview-sorting-custom-block_3-vb

        Private Sub radGridView_Sorting3(sender As Object, e As GridViewSortingEventArgs)
            Dim employees As IQueryable(Of Employee) = New List(Of Employee)().AsQueryable()

            ' >> radgridview-sorting-custom-block_4-vb
            'Via the SortPropertyName value get 
            'the value of the property to sort your data by.
            employees = employees.OrderBy(Function(employee) employee.GetType().GetProperty(TryCast(e.Column, GridViewDataColumn).GetDataMemberName()).GetValue(employee, Nothing))
            ' << radgridview-sorting-custom-block_4-vb

            ' >> radgridview-sorting-custom-block_5-vb
            e.DataControl.ItemsSource = employees.ToList()
            e.Cancel = True
            ' << radgridview-sorting-custom-block_5-vb
        End Sub

        ' >> radgridview-sorting-custom-block_6-vb
        Private Sub CustomSortingGrid_Sorting(sender As Object, e As GridViewSortingEventArgs)
            'Gets the value of the ItemsSource property as IEnumerable.
            Dim employees As IEnumerable(Of Employee) = TryCast(e.DataControl.ItemsSource, IEnumerable(Of Employee))
            'Checks if the value of the collection is null.
            If employees Is Nothing Then
                e.Cancel = True
                Return
            End If
            'If the sorting state is none, sort the items ascending.
            If e.OldSortingState = SortingState.None Then
                e.NewSortingState = SortingState.Ascending
                employees = employees.OrderBy(Function(employee) employee.GetType().GetProperty(TryCast(e.Column, GridViewDataColumn).GetDataMemberName()).GetValue(employee, Nothing))
                'If the sorting state is ascending, sort the items descending.
            ElseIf e.OldSortingState = SortingState.Ascending Then
                e.NewSortingState = SortingState.Descending
                'If the sorting state is descending, apply default sorting to the items.
                employees = employees.OrderByDescending(Function(employee) employee.GetType().GetProperty(TryCast(e.Column, GridViewDataColumn).GetDataMemberName()).GetValue(employee, Nothing))
            Else
                e.NewSortingState = SortingState.None
                employees = employees.OrderBy(Function(employee) employee.Id)
            End If
            'Set the sorted collection as source of the RadGridView
            e.DataControl.ItemsSource = employees.ToList()
            e.Cancel = True
        End Sub
        ' << radgridview-sorting-custom-block_6-vb
    End Class
End Namespace
