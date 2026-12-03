Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class ColumnsHowToCheckboxColumnClicks
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radgridview-columns-how-to-checkbox-column-clicks-1_clicks_solution-vb
        Private Sub gridView_AutoGeneratingColumn(sender As Object, e As GridViewAutoGeneratingColumnEventArgs)
            Dim dataColumn = TryCast(e.Column, GridViewDataColumn)

            If dataColumn IsNot Nothing Then
                If Equals(dataColumn.UniqueName.ToString(), "IsChampion") Then
                    ' create GridViewCheckBoxColumn
                    Dim newColumn As GridViewCheckBoxColumn = New GridViewCheckBoxColumn()
                    newColumn.DataMemberBinding = dataColumn.DataMemberBinding
                    newColumn.Header = dataColumn.Header
                    newColumn.UniqueName = dataColumn.UniqueName
                    newColumn.EditTriggers = Telerik.Windows.Controls.GridView.GridViewEditTriggers.CellClick
                    newColumn.AutoSelectOnEdit = True
                    e.Column = newColumn
                End If
            End If
        End Sub
        ' << radgridview-columns-how-to-checkbox-column-clicks-1_clicks_solution-vb
    End Class
End Namespace
