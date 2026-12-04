Imports System.Windows
Imports Telerik.Windows.Controls
Imports Telerik.Windows.Data

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class ColumnsAggregateFunctions
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()


            ' >> radgridview-columns-aggregate-functions-example_2_populating_the_aggregatefunctions_collection_in_code-vb
            Dim countFunction = New CountFunction() With {
                .Caption = "Number of clubs: "
            }
            Dim maxCapacityFunction = New MaxFunction() With {
                .Caption = "Maximum capacity: ",
                .SourceField = "StadiumCapacity"
            }
            Dim column = Me.clubsGrid.Columns("Name")
            column.AggregateFunctions.Add(countFunction)
            column.AggregateFunctions.Add(maxCapacityFunction)
            ' << radgridview-columns-aggregate-functions-example_2_populating_the_aggregatefunctions_collection_in_code-vb
        End Sub


        ' >> radgridview-columns-aggregate-functions-example_3_configuring_column_on_autogeneratingcolumn-vb
        Private Sub clubsGrid_AutoGeneratingColumn(sender As Object, e As GridViewAutoGeneratingColumnEventArgs)
            Dim dataColumn = TryCast(e.Column, GridViewBoundColumnBase)
            If Equals(dataColumn.DataMemberBinding.Path.Path, "Name") Then
                Dim countFunction = New CountFunction() With {
                    .Caption = "Number of clubs: "
                }
                e.Column.AggregateFunctions.Add(countFunction)
            End If
        End Sub
        ' << radgridview-columns-aggregate-functions-example_3_configuring_column_on_autogeneratingcolumn-vb

        Private radGridView As RadGridView

        ' >> radgridview-columns-aggregate-functions-example_5_invoke_calculateaggregates_method-vb

        Private Sub Button1_Click(sender As Object, e As RoutedEventArgs)
            radGridView.CalculateAggregates()
        End Sub
        ' << radgridview-columns-aggregate-functions-example_5_invoke_calculateaggregates_method-vb

        ' >> radgridview-columns-aggregate-functions-example_7_adding_a_default_aggregatefunction-vb
        Public Class MyColumn
            Inherits GridViewDataColumn
            Public Sub New()

            End Sub

            Public Overrides Sub EndInit()
                AggregateFunctions.Add(New SumFunction())

                MyBase.EndInit()
            End Sub
        End Class
        ' << radgridview-columns-aggregate-functions-example_7_adding_a_default_aggregatefunction-vb
    End Class
End Namespace
