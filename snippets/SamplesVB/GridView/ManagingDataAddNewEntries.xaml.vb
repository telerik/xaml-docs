Imports Telerik.Windows.Controls
Imports System.Windows
Imports Telerik.Windows.Controls.GridView
Imports System.Data

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class ManagingDataAddNewEntries
        Inherits Window
        Public Class Employee
            Public Property FirstName As String
            Public Property LastName As String
        End Class

        Public Sub New()
            Me.InitializeComponent()

            ' >> radgridview-managing-data-add-new-entries-adding_new_rows_with_begininsert-vb
            Me.radGridView.BeginInsert()
            ' << radgridview-managing-data-add-new-entries-adding_new_rows_with_begininsert-vb
        End Sub

        ' >> radgridview-managing-data-add-new-entries-the_addingnewdataitem_event_handler-vb
        Private Sub radGridView_AddingNewDataItem(sender As Object, e As GridViewAddingNewEventArgs)
            Dim employee = New Employee()
            employee.FirstName = "John"
            employee.LastName = "Doe"
            e.NewObject = employee
        End Sub
        ' << radgridview-managing-data-add-new-entries-the_addingnewdataitem_event_handler-vb

        Private dataSource As DataTable

        ' >> radgridview-managing-data-add-new-entries-adding_a_new_item_to_a_datatable-vb
        Private Sub radGridView_AddingNewDataItem2(sender As Object, e As GridViewAddingNewEventArgs)
            e.Cancel = True
            Dim newRow = dataSource.DefaultView.AddNew()
            newRow("FirstName") = "John"
            newRow("LastName") = "Doe"
            e.NewObject = newRow
        End Sub
        ' << radgridview-managing-data-add-new-entries-adding_a_new_item_to_a_datatable-vb

        ' >> radgridview-managing-data-add-new-entries-handling_the_roweditended_event-vb
        Private Sub radGridView_RowEditEnded(sender As Object, e As GridViewRowEditEndedEventArgs)
            If e.EditAction = GridViewEditAction.Cancel Then
                Return
            End If
            If e.EditOperationType = GridViewEditOperationType.Insert Then
                'Add the new entry to the data base.
            End If
        End Sub
        ' << radgridview-managing-data-add-new-entries-handling_the_roweditended_event-vb
    End Class
End Namespace
