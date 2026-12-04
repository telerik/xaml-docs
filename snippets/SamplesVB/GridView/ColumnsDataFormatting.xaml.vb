Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class ColumnsDataFormatting
        Inherits Window
        Private radGridView As RadGridView

        Public Sub New()
            Me.InitializeComponent()

            ' >> radgridview-columns-data-formatting-example_1_set_dataformatstring_property_of_datetime_column-vb
            CType(radGridView.Columns("OrderDate"), GridViewDataColumn).DataFormatString = "{0:dd, MMM, yyyy}"
            ' or
            CType(radGridView.Columns("OrderDate"), GridViewDataColumn).DataFormatString = "dd, MMM, yyyy"
            ' << radgridview-columns-data-formatting-example_1_set_dataformatstring_property_of_datetime_column-vb
        End Sub
    End Class
End Namespace
