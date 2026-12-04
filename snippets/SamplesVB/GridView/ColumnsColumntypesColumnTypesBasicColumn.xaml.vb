Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class ColumnsColumntypesColumnTypesBasicColumn
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
            ' >> radgridview-columns-columntypes-column-types-basic-column-example_2_define_gridviewcolumn_in_code-vb
            Dim column As GridViewColumn = New GridViewColumn()
            column.Header = "My Column"
            column.CellTemplate = TryCast(Me.radGridView.Resources("gridViewColumCellTemplate"), DataTemplate)
            Me.radGridView.Columns.Add(column)
            ' << radgridview-columns-columntypes-column-types-basic-column-example_2_define_gridviewcolumn_in_code-vb
        End Sub
    End Class
End Namespace
