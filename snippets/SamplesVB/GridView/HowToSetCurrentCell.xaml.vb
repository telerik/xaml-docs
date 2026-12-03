Imports Telerik.Windows.Controls
Imports System.Windows
Imports System

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class HowToSetCurrentCell
        Inherits Window
        Private gridView As RadGridView
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radgridview-how-to-set-current-cell-example_1_setting_the_current_cell_via_an_item_and_a_column-vb
        Private Sub gridView_Loaded(sender As Object, e As EventArgs)
            gridView.CurrentCellInfo = New GridViewCellInfo(gridView.Items(5), gridView.Columns("Number"))
            gridView.Focus()
        End Sub
        ' << radgridview-how-to-set-current-cell-example_1_setting_the_current_cell_via_an_item_and_a_column-vb
    End Class
End Namespace
