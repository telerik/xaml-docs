Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Windows.Controls

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class EventsEdit
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()

            ' >> radgridview-events-edit-block_2-vb
            AddHandler Me.radGridView.BeginningEdit, AddressOf Me.radGridView_BeginningEdit
            ' << radgridview-events-edit-block_2-vb

            ' >> radgridview-events-edit-block_8-vb
            AddHandler Me.radGridView.CellEditEnded, AddressOf Me.radGridView_CellEditEnded
            ' << radgridview-events-edit-block_8-vb

            ' >> radgridview-events-edit-block_11-vb
            AddHandler Me.radGridView.RowEditEnded, AddressOf Me.radGridView_RowEditEnded
            ' << radgridview-events-edit-block_11-vb
        End Sub

        ' >> radgridview-events-edit-block_3-vb
        Private Sub radGridView_CancelBeginningEdit(sender As Object, e As GridViewBeginningEditRoutedEventArgs)
            e.Cancel = True
        End Sub
        ' << radgridview-events-edit-block_3-vb

        ' >> radgridview-events-edit-block_4-vb
        Private Sub radGridView_BeginningEdit(sender As Object, e As GridViewBeginningEditRoutedEventArgs)
            If Equals(e.Cell.Column.UniqueName, "CustomerID") Then
                ToolTipService.SetToolTip(e.Cell, "Editing the ID may result in inconsistency in the database")
            End If
        End Sub
        ' << radgridview-events-edit-block_4-vb

        ' >> radgridview-events-edit-block_5-vb
        Private Sub clubsGrid_PreparingCellForEdit(sender As Object, e As GridViewPreparingCellForEditEventArgs)
            If Equals(CStr(e.Column.Header), "Name") Then
                Dim tb = TryCast(e.EditingElement, TextBox)
                tb.TextWrapping = TextWrapping.Wrap
            End If
        End Sub
        ' << radgridview-events-edit-block_5-vb

        ' >> radgridview-events-edit-block_6-vb
        Private Sub clubsGrid_PreparedCellForEdit(sender As Object, e As GridViewPreparingCellForEditEventArgs)
            If Equals(CStr(e.Column.Header), "Name") Then
                Dim tb = TryCast(e.EditingElement, TextBox)
                'remove the selection of the text
                tb.SelectionLength = 0
            End If
        End Sub
        ' << radgridview-events-edit-block_6-vb

        Public Class Employee
        End Class


        ' >> radgridview-events-edit-block_9-vb
        Private Sub radGridView_CellEditEnded(sender As Object, e As GridViewCellEditEndedEventArgs)
            Dim editedEmployee As Employee = TryCast(e.Cell.DataContext, Employee)
            Dim propertyName = e.Cell.Column.UniqueName
            MessageBox.Show(String.Format("Property {0} is edited and newValue is {1}", propertyName, e.NewData))
        End Sub
        ' << radgridview-events-edit-block_9-vb

        Private textBlock1 As TextBlock

        ' >> radgridview-events-edit-block_12-vb
        Private Sub radGridView_RowEditEnded(sender As Object, e As GridViewRowEditEndedEventArgs)
            Dim newEmployee As Employee = TryCast(e.NewData, Employee)
            If newEmployee IsNot Nothing Then
                textBlock1.Text = "e.NewData contains: " & newEmployee.ToString()
            End If
        End Sub
        ' << radgridview-events-edit-block_12-vb
    End Class
End Namespace
