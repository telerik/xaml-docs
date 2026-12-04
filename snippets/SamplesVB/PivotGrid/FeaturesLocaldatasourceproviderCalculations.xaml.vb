Imports System.Windows
Imports Telerik.Pivot.Core
Imports Telerik.Pivot.Core.Aggregates
Imports Telerik.Pivot.Core.Totals

Namespace WpfApplication.SamplesCS.PivotGrid
    Public Partial Class FeaturesLocaldatasourceproviderCalculations
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub DifferenceFromExample()
            ' >> radpivotgrid-features-localdatasourceprovider-calculations-block_2-vb
            Dim aggregate As PropertyAggregateDescription = New PropertyAggregateDescription()
            aggregate.AggregateFunction = AggregateFunctions.Sum
            aggregate.PropertyName = "Price"
            aggregate.TotalFormat = New DifferenceFrom() With {
                .Axis = PivotAxis.Rows,
                .Level = 0,
                .GroupName = "Pen"
            }
            ' << radpivotgrid-features-localdatasourceprovider-calculations-block_2-vb
        End Sub

        Private Sub DifferenceFromNextExample()
            ' >> radpivotgrid-features-localdatasourceprovider-calculations-block_4-vb
            Dim aggregate As PropertyAggregateDescription = New PropertyAggregateDescription()
            aggregate.AggregateFunction = AggregateFunctions.Sum
            aggregate.PropertyName = "Price"
            aggregate.TotalFormat = New DifferenceFromNext() With {
                .Axis = PivotAxis.Rows,
                .Level = 0
            }
            ' << radpivotgrid-features-localdatasourceprovider-calculations-block_4-vb
        End Sub

        Private Sub PercentDifferenceFromExample()
            ' >> radpivotgrid-features-localdatasourceprovider-calculations-block_6-vb
            Dim aggregate As PropertyAggregateDescription = New PropertyAggregateDescription()
            aggregate.AggregateFunction = AggregateFunctions.Sum
            aggregate.PropertyName = "Price"
            aggregate.TotalFormat = New PercentDifferenceFrom() With {
                .Axis = PivotAxis.Rows,
                .Level = 0,
                .GroupName = "Pen"
            }
            ' << radpivotgrid-features-localdatasourceprovider-calculations-block_6-vb
        End Sub

        Private Sub IndexExample()
            ' >> radpivotgrid-features-localdatasourceprovider-calculations-block_8-vb
            Dim aggregate As PropertyAggregateDescription = New PropertyAggregateDescription()
            aggregate.AggregateFunction = AggregateFunctions.Sum
            aggregate.PropertyName = "Price"
            aggregate.TotalFormat = New Index()
            ' << radpivotgrid-features-localdatasourceprovider-calculations-block_8-vb
        End Sub

        Private Sub RunningTotalsInExample()
            ' >> radpivotgrid-features-localdatasourceprovider-calculations-block_10-vb
            Dim aggregate As PropertyAggregateDescription = New PropertyAggregateDescription()
            aggregate.AggregateFunction = AggregateFunctions.Sum
            aggregate.PropertyName = "Price"
            aggregate.TotalFormat = New RunningTotalsIn() With {
                .Axis = PivotAxis.Rows,
                .Level = 0
            }
            ' << radpivotgrid-features-localdatasourceprovider-calculations-block_10-vb
        End Sub

        Private Sub PercentRunningTotalsInExample()
            ' >> radpivotgrid-features-localdatasourceprovider-calculations-block_12-vb
            Dim aggregate As PropertyAggregateDescription = New PropertyAggregateDescription()
            aggregate.AggregateFunction = AggregateFunctions.Sum
            aggregate.PropertyName = "Price"
            aggregate.TotalFormat = New PercentRunningTotalsIn() With {
                .Axis = PivotAxis.Rows,
                .Level = 0
            }
            ' << radpivotgrid-features-localdatasourceprovider-calculations-block_12-vb
        End Sub

        Private Sub RankTotalsExample()
            ' >> radpivotgrid-features-localdatasourceprovider-calculations-block_14-vb
            Dim aggregate As PropertyAggregateDescription = New PropertyAggregateDescription()
            aggregate.AggregateFunction = AggregateFunctions.Sum
            aggregate.PropertyName = "Price"
            aggregate.TotalFormat = New RankTotals() With {
                .Axis = PivotAxis.Rows,
                .Level = 0
            }
            ' << radpivotgrid-features-localdatasourceprovider-calculations-block_14-vb
        End Sub

        Private Sub DifferenceFromExample2()
            ' >> radpivotgrid-features-localdatasourceprovider-calculations-block_16-vb
            Dim aggregate As PropertyAggregateDescription = New PropertyAggregateDescription()
            aggregate.AggregateFunction = AggregateFunctions.Sum
            aggregate.PropertyName = "Price"
            aggregate.TotalFormat = New DifferenceFrom() With {
                .Axis = PivotAxis.Rows,
                .Level = 0,
                .GroupName = "Pen"
            }
            ' << radpivotgrid-features-localdatasourceprovider-calculations-block_16-vb
        End Sub



    End Class
End Namespace
