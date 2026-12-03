Imports System.Collections.Generic
Imports System.Windows
Imports Telerik.Pivot.Core
Imports Telerik.Pivot.Core.Aggregates
Imports Telerik.Pivot.Queryable

Namespace WpfApplication.SamplesCS.PivotGrid
    Public Partial Class FeaturesQueryabledataproviderQueryableCalcFields
        Inherits Window
        Private dataProvider As QueryableDataProvider = New QueryableDataProvider()
        Public Sub New()
            Me.InitializeComponent()

            ' >> radpivotgrid-features-queryabledataprovider-queryable-calc-fields-block_3-vb
            Dim queryableCalculatedField = New CommissionCalculatedField()
            queryableCalculatedField.Name = "Commission"
            dataProvider.CalculatedFields.Add(queryableCalculatedField)
            ' << radpivotgrid-features-queryabledataprovider-queryable-calc-fields-block_3-vb

            ' >> radpivotgrid-features-queryabledataprovider-queryable-calc-fields-block_5-vb
            Dim queryableCalculatedAggregate = New QueryableCalculatedAggregateDescription()
            queryableCalculatedAggregate.CalculatedFieldName = "Commission"
            dataProvider.AggregateDescriptions.Add(queryableCalculatedAggregate)
            ' << radpivotgrid-features-queryabledataprovider-queryable-calc-fields-block_5-vb
        End Sub

        ' >> radpivotgrid-features-queryabledataprovider-queryable-calc-fields-block_1-vb
        Public Class CommissionCalculatedField
            Inherits CalculatedField
            Private extendPriceField As RequiredField

            Public Sub New()
                Name = "Commission"
                extendPriceField = RequiredField.ForProperty("ExtendedPrice")
            End Sub

            Protected Overrides Iterator Function RequiredFields() As IEnumerable(Of RequiredField)
                Yield extendPriceField
            End Function

            Protected Overrides Function CalculateValue(aggregateValues As IAggregateValues) As AggregateValue
                Dim aggregateValue = aggregateValues.GetAggregateValue(extendPriceField)
                If aggregateValue.IsError() Then
                    Return aggregateValue
                End If

                Dim extendedPrice As Double = aggregateValue.ConvertOrDefault(Of Double)()
                If extendedPrice > 15000 Then
                    Return New DoubleAggregateValue(extendedPrice * 0.1)
                End If

                Return Nothing
            End Function
        End Class
        ' << radpivotgrid-features-queryabledataprovider-queryable-calc-fields-block_1-vb


    End Class
End Namespace
