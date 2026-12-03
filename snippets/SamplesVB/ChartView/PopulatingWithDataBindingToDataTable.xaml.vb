Imports System
Imports System.Windows
Imports System.Data

Namespace WpfApplication.SamplesCS.ChartView
    Public Partial Class PopulatingWithDataBindingToDataTable
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
            ' >> radchartview-populating-with-data-binding-to-data-table-block_2-vb
            Dim dt As DataTable = New DataTable()
            dt.Columns.Add("Expected", GetType(Double))
            dt.Columns.Add("Actual", GetType(Double))
            dt.Columns.Add("Month", GetType(Date))

            dt.Rows.Add(30, 28, New DateTime(2013, 1, 1))
            dt.Rows.Add(45, 32, New DateTime(2013, 3, 1))
            dt.Rows.Add(5, 23, New DateTime(2013, 5, 1))
            dt.Rows.Add(10, 7, New DateTime(2013, 7, 1))
            dt.Rows.Add(3, 2, New DateTime(2013, 11, 1))
            dt.Rows.Add(7, 10, New DateTime(2013, 12, 1))

            DataContext = dt.Rows
            ' << radchartview-populating-with-data-binding-to-data-table-block_2-vb

            ' >> radchartview-populating-with-data-binding-to-data-table-block_3-vb
            Me.barSeries1.ValueBinding = New Telerik.Windows.Controls.ChartView.GenericDataPointBinding(Of DataRow, Double)() With {
    .ValueSelector = Function(row) row("Actual")
}

            Me.barSeries1.CategoryBinding = New Telerik.Windows.Controls.ChartView.GenericDataPointBinding(Of DataRow, Date)() With {
    .ValueSelector = Function(row) row("Month")
}

            Me.barSeries2.ValueBinding = New Telerik.Windows.Controls.ChartView.GenericDataPointBinding(Of DataRow, Double)() With {
    .ValueSelector = Function(row) row("Expected")
}

            Me.barSeries2.CategoryBinding = New Telerik.Windows.Controls.ChartView.GenericDataPointBinding(Of DataRow, Date)() With {
    .ValueSelector = Function(row) row("Month")
}
            ' << radchartview-populating-with-data-binding-to-data-table-block_3-vb
        End Sub




    End Class
End Namespace
