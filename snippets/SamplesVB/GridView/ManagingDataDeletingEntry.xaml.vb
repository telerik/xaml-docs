Imports System.Windows
Imports System.Collections.ObjectModel

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class ManagingDataDeletingEntry
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Public Class Employee

        End Class

        ' >> radgridview-managing-data-deleting-entry-block_2-vb
        Private Sub Button_Click(sender As Object, e As RoutedEventArgs)
            Dim itemsToRemove As ObservableCollection(Of Employee) = New ObservableCollection(Of Employee)()

            For Each item As Employee In Me.radGridView.SelectedItems
                itemsToRemove.Add(item)
            Next
            For Each item In itemsToRemove
                CType(Me.radGridView.ItemsSource, ObservableCollection(Of Employee)).Remove(item)
            Next
        End Sub
        ' << radgridview-managing-data-deleting-entry-block_2-vb

        ' >> radgridview-managing-data-deleting-entry-block_3-vb
        Private Sub Button2_Click(sender As Object, e As RoutedEventArgs)
            If Me.radGridView.SelectedItems.Count = 0 Then
                Return
            End If

            Dim itemsToRemove As ObservableCollection(Of Employee) = New ObservableCollection(Of Employee)()

            'Remove the items from the RadGridView
            For Each item In Me.radGridView.SelectedItems
                itemsToRemove.Add(TryCast(item, Employee))
            Next
            For Each item In itemsToRemove
                CType(Me.radGridView.ItemsSource, ObservableCollection(Of Employee)).Remove(TryCast(item, Employee))
            Next
        End Sub
        ' << radgridview-managing-data-deleting-entry-block_3-vb
    End Class
End Namespace
