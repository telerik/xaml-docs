Imports System.Linq
Imports System.Windows
Imports Telerik.Pivot.Core
Imports Telerik.Pivot.Core.Aggregates
Imports Telerik.Pivot.Queryable

Namespace WpfApplication.SamplesCS.PivotGrid
    Public Partial Class FeaturesQueryabledataproviderQueryableCalcItems
        Inherits Window
        Private dataProvider As QueryableDataProvider = New QueryableDataProvider()
        Public Sub New()
            Me.InitializeComponent()
            ' >> radpivotgrid-features-queryabledataprovider-queryable-calc-items-block_3-vb
            Dim propertyGroupDescription = New QueryablePropertyGroupDescription()
            propertyGroupDescription.PropertyName = "Salesperson"
            Dim calculatedItem = New MenAverageSales()
            calculatedItem.GroupName = "Average Sales (Men)"
            propertyGroupDescription.CalculatedItems.Add(calculatedItem)
            dataProvider.ColumnGroupDescriptions.Add(propertyGroupDescription)
            ' << radpivotgrid-features-queryabledataprovider-queryable-calc-items-block_3-vb
        End Sub





        ' >> radpivotgrid-features-queryabledataprovider-queryable-calc-items-block_4-vb
        Private Sub QueryableDataProvider_PrepareDescriptionForField(sender As Object, e As PrepareDescriptionForFieldEventArgs)
            If e.DescriptionType = DataProviderDescriptionType.Group AndAlso Equals(e.FieldInfo.DisplayName, "Salesperson") Then
                Dim description = TryCast(e.Description, QueryablePropertyGroupDescription)

                If description IsNot Nothing Then
                    Dim calculatedItem = New MenAverageSales()
                    calculatedItem.GroupName = "Average Sales (Men)"
                    description.CalculatedItems.Add(calculatedItem)
                End If
            End If
        End Sub
        ' << radpivotgrid-features-queryabledataprovider-queryable-calc-items-block_4-vb
        Private Sub Test1()


            ' >> radpivotgrid-features-queryabledataprovider-queryable-calc-items-block_6-vb
            Dim salesPersonGroupDescription = New QueryablePropertyGroupDescription()
            salesPersonGroupDescription.PropertyName = "Salesperson"
            Dim menAvgSalesCalculatedItem = New MenAverageSales()
            menAvgSalesCalculatedItem.GroupName = "Average Sales (Men)"
            menAvgSalesCalculatedItem.SolveOrder = 1
            salesPersonGroupDescription.CalculatedItems.Add(menAvgSalesCalculatedItem)

            Dim countryGroupDescription = New QueryablePropertyGroupDescription()
            countryGroupDescription.PropertyName = "Country"
            Dim caCalculatedItem = New CA()
            caCalculatedItem.GroupName = "CA"
            caCalculatedItem.SolveOrder = 2
            countryGroupDescription.CalculatedItems.Add(caCalculatedItem)

            dataProvider.ColumnGroupDescriptions.Add(salesPersonGroupDescription)
            dataProvider.RowGroupDescriptions.Add(countryGroupDescription)
            ' << radpivotgrid-features-queryabledataprovider-queryable-calc-items-block_6-vb
        End Sub


    End Class
    Public Class CA
        Inherits CalculatedItem
        Protected Overrides Function GetValue(aggregateSummaryValues As IAggregateSummaryValues) As AggregateValue
            Throw New NotImplementedException()
        End Function
    End Class
    ' >> radpivotgrid-features-queryabledataprovider-queryable-calc-items-block_1-vb
    Public Class MenAverageSales
        Inherits CalculatedItem
        Protected Overrides Function GetValue(aggregateSummaryValues As IAggregateSummaryValues) As AggregateValue
            Dim aggregateValues = {aggregateSummaryValues.GetAggregateValue("Andrew Fuller"), aggregateSummaryValues.GetAggregateValue("Michael Suyama"), aggregateSummaryValues.GetAggregateValue("Robert King"), aggregateSummaryValues.GetAggregateValue("Steven Buchanan")}

            If aggregateValues.ContainsError() Then
                Return AggregateValue.ErrorAggregateValue
            End If

            Dim average As Double = aggregateValues.Average(Function(av) av.ConvertOrDefault(Of Double)())
            Return New DoubleAggregateValue(average)
        End Function
    End Class
    ' << radpivotgrid-features-queryabledataprovider-queryable-calc-items-block_1-vb
End Namespace
