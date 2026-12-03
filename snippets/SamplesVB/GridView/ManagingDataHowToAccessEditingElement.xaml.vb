Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Windows.Controls

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class ManagingDataHowToAccessEditingElement
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radgridview-managing-data-how-to-access-editing-element-block_1-vb
        Private Sub clubsGrid_PreparingCellForEdit(sender As Object, e As GridViewPreparingCellForEditEventArgs)
            If Equals(CStr(e.Column.Header), "Name") Then
                Dim tb = TryCast(e.EditingElement, TextBox)
                tb.TextWrapping = TextWrapping.Wrap
            End If
        End Sub
        ' << radgridview-managing-data-how-to-access-editing-element-block_1-vb

        ' >> radgridview-managing-data-how-to-access-editing-element-block_2-vb
        Private Sub clubsGrid_PreparedCellForEdit(sender As Object, e As GridViewPreparingCellForEditEventArgs)
            If Equals(CStr(e.Column.Header), "Name") Then
                Dim tb = TryCast(e.EditingElement, TextBox)
                tb.SelectionLength = 0
                tb.SelectionStart = tb.Text.Length
            End If
        End Sub
        ' << radgridview-managing-data-how-to-access-editing-element-block_2-vb
    End Class
End Namespace
