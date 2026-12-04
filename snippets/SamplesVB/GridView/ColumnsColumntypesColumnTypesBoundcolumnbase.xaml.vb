Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Linq

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class ColumnsColumntypesColumnTypesBoundcolumnbase
        Inherits Window
        Private RadGridView1 As RadGridView
        Public Sub New()
            Me.InitializeComponent()

            ' >> radgridview-columns-columntypes-column-types-boundcolumnbase-example_1_iterating_over_cells_in_all_visible_columns_and_accessing_their_values-vb
            Dim visibleColumns = RadGridView1.Columns.OfType(Of GridViewBoundColumnBase)().Where(Function(c) c.IsVisible).OrderBy(Function(c) c.DisplayIndex).ToList()
            For i = 0 To RadGridView1.Items.Count - 1
                For j = 0 To visibleColumns.Count - 1
                    Dim value = visibleColumns(j).GetValueForItem(RadGridView1.Items(i))
                Next
            Next
            ' << radgridview-columns-columntypes-column-types-boundcolumnbase-example_1_iterating_over_cells_in_all_visible_columns_and_accessing_their_values-vb
        End Sub
    End Class


End Namespace
