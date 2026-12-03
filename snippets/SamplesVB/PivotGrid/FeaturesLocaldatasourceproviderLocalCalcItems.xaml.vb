Imports System.Linq
Imports System.Windows
Imports Telerik.Pivot.Core
Imports Telerik.Pivot.Core.Aggregates

Namespace WpfApplication.SamplesCS.PivotGrid
    Public Partial Class FeaturesLocaldatasourceproviderLocalCalcItems
        Inherits Window
        Private dataProvider As LocalDataSourceProvider = New LocalDataSourceProvider()
        Public Sub New()
            Me.InitializeComponent()
            ' >> radpivotgrid-features-localdatasourceprovider-local-calc-items-block_3-vb
            Dim propertyGroupDescription = New PropertyGroupDescription()
            propertyGroupDescription.PropertyName = "Salesperson"
            Dim calculatedItem = New MenAverageSales()
            calculatedItem.GroupName = "Average Sales (Men)"
            propertyGroupDescription.CalculatedItems.Add(calculatedItem)
            dataProvider.ColumnGroupDescriptions.Add(propertyGroupDescription)
            ' << radpivotgrid-features-localdatasourceprovider-local-calc-items-block_3-vb

            ' >> radpivotgrid-features-localdatasourceprovider-local-calc-items-block_6-vb
            Dim salesPersonGroupDescription = New PropertyGroupDescription()
            salesPersonGroupDescription.PropertyName = "Salesperson"
            Dim menAvgSalesCalculatedItem = New MenAverageSales()
            menAvgSalesCalculatedItem.GroupName = "Average Sales (Men)"
            menAvgSalesCalculatedItem.SolveOrder = 1
            salesPersonGroupDescription.CalculatedItems.Add(menAvgSalesCalculatedItem)

            Dim countryGroupDescription = New PropertyGroupDescription()
            countryGroupDescription.PropertyName = "Country"
            Dim caCalculatedItem = New CA()
            caCalculatedItem.GroupName = "CA"
            caCalculatedItem.SolveOrder = 2
            countryGroupDescription.CalculatedItems.Add(caCalculatedItem)

            dataProvider.ColumnGroupDescriptions.Add(salesPersonGroupDescription)
            dataProvider.RowGroupDescriptions.Add(countryGroupDescription)
            ' << radpivotgrid-features-localdatasourceprovider-local-calc-items-block_6-vb
        End Sub

        ' >> radpivotgrid-features-localdatasourceprovider-local-calc-items-block_1-vb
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
        ' << radpivotgrid-features-localdatasourceprovider-local-calc-items-block_1-vb



        ' >> radpivotgrid-features-localdatasourceprovider-local-calc-items-block_4-vb
        Private Sub LocalDataSourceProvider_PrepareDescriptionForField(sender As Object, e As PrepareDescriptionForFieldEventArgs)
            If e.DescriptionType = DataProviderDescriptionType.Group AndAlso Equals(e.FieldInfo.DisplayName, "Salesperson") Then
                Dim description = TryCast(e.Description, PropertyGroupDescription)

                If description IsNot Nothing Then
                    Dim calculatedItem = New MenAverageSales()
                    calculatedItem.GroupName = "Average Sales (Men)"
                    description.CalculatedItems.Add(calculatedItem)
                End If
            End If
        End Sub
        ' << radpivotgrid-features-localdatasourceprovider-local-calc-items-block_4-vb

        Private Class CA
            Inherits CalculatedItem
            Protected Overrides Function GetValue(aggregateSummaryValues As IAggregateSummaryValues) As AggregateValue
                Throw New NotImplementedException()
            End Function
        End Class

    End Class
End Namespace
