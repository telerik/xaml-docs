Imports System.Windows
Imports Telerik.Pivot.Core
Imports Telerik.Pivot.Core.Aggregates

Namespace WpfApplication.SamplesCS.PivotGrid
    Public Partial Class FeaturesLocaldatasourceproviderAggregationFunctions
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
            ' >> radpivotgrid-features-localdatasourceprovider-aggregation-functions-block_2-vb
            Dim aggregate As PropertyAggregateDescription = New PropertyAggregateDescription()
            aggregate.PropertyName = "Price"
            aggregate.AggregateFunction = AggregateFunctions.StdDevP
            ' << radpivotgrid-features-localdatasourceprovider-aggregation-functions-block_2-vb
        End Sub



    End Class
End Namespace
