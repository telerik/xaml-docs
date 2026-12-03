Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Windows.Data

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class ColumnsColumntypesColumnTypesDataColumn
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()

            ' >> radgridview-columns-columntypes-column-types-data-column-example_2_define_gridviewdatacolumn_in_code-vb
            Dim column As GridViewDataColumn = New GridViewDataColumn()
            column.DataMemberBinding = New Binding("Id")
            Me.radGridView.Columns.Add(column)
            ' << radgridview-columns-columntypes-column-types-data-column-example_2_define_gridviewdatacolumn_in_code-vb
        End Sub
    End Class
End Namespace
