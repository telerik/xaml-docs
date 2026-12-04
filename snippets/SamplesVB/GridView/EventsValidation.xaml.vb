Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class EventsValidation
        Inherits Window
        Private radGridView As RadGridView

        Public Sub New()
            Me.InitializeComponent()

            ' >> radgridview-events-validation-block_2-vb
            AddHandler radGridView.CellValidating, AddressOf radGridView_CellValidating
            ' << radgridview-events-validation-block_2-vb

            ' >> radgridview-events-validation-block_5-vb
            AddHandler radGridView.CellValidated, AddressOf radGridView_CellValidated
            ' << radgridview-events-validation-block_5-vb

            ' >> radgridview-events-validation-block_7-vb
            AddHandler radGridView.RowValidating, AddressOf radGridView_RowValidating
            ' << radgridview-events-validation-block_7-vb

            ' >> radgridview-events-validation-block_11-vb
            AddHandler radGridView.RowValidated, AddressOf radGridView_RowValidated
            ' << radgridview-events-validation-block_11-vb
        End Sub

        Private Sub radGridView_RowValidated(sender As Object, e As GridViewRowValidatedEventArgs)
            Throw New NotImplementedException()
        End Sub

        Private Sub radGridView_CellValidated(sender As Object, e As GridViewCellValidatedEventArgs)
            Throw New NotImplementedException()
        End Sub

        ' >> radgridview-events-validation-block_3-vb
        Private Sub radGridView_CellValidating(sender As Object, e As GridViewCellValidatingEventArgs)
            If Equals(e.Cell.Column.UniqueName, "CountryId") Then
                Dim newValue As Integer = Integer.Parse(e.NewValue.ToString())
                If newValue < 0 OrElse newValue > 12 Then
                    e.IsValid = False
                    e.ErrorMessage = "The entered value must be between 0 and 12"
                End If
            End If
        End Sub
        ' << radgridview-events-validation-block_3-vb

        ' >> radgridview-events-validation-block_8-vb
        Private Sub radGridView_RowValidating(sender As Object, e As GridViewRowValidatingEventArgs)
            e.IsValid = False
        End Sub
        ' << radgridview-events-validation-block_8-vb

        ' >> radgridview-events-validation-block_9-vb
        Private Sub radGridView_RowValidating1(sender As Object, e As GridViewRowValidatingEventArgs)
            If e.EditOperationType = Telerik.Windows.Controls.GridView.GridViewEditOperationType.None Then
                Return
            Else
                ' execute the validation
            End If
        End Sub
        ' << radgridview-events-validation-block_9-vb


    End Class
End Namespace
