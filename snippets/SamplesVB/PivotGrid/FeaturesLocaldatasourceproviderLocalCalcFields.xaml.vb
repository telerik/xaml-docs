Imports System.Collections.Generic
Imports System.Windows
Imports Telerik.Pivot.Core
Imports Telerik.Pivot.Core.Aggregates

Namespace WpfApplication.SamplesCS.PivotGrid
    Public Partial Class FeaturesLocaldatasourceproviderLocalCalcFields
        Inherits Window
        Private dataProvider As LocalDataSourceProvider = New LocalDataSourceProvider()
        Public Sub New()
            Me.InitializeComponent()
            ' >> radpivotgrid-features-localdatasourceprovider-local-calc-fields-block_3-vb
            Dim calculatedField = New CommissionCalculatedField()
            calculatedField.Name = "Commission"
            dataProvider.CalculatedFields.Add(calculatedField)
            ' << radpivotgrid-features-localdatasourceprovider-local-calc-fields-block_3-vb

            ' >> radpivotgrid-features-localdatasourceprovider-local-calc-fields-block_5-vb
            Dim calculatedAggregate = New CalculatedAggregateDescription()
            calculatedAggregate.CalculatedFieldName = "Commission"
            dataProvider.AggregateDescriptions.Add(calculatedAggregate)
            ' << radpivotgrid-features-localdatasourceprovider-local-calc-fields-block_5-vb
        End Sub
    End Class
    ' >> radpivotgrid-features-localdatasourceprovider-local-calc-fields-block_1-vb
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
    ' << radpivotgrid-features-localdatasourceprovider-local-calc-fields-block_1-vb
End Namespace
