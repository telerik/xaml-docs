Imports System.Windows
Imports Telerik.Pivot.Queryable
Imports Telerik.Pivot.Core.Filtering
Imports Telerik.Pivot.Core

Namespace WpfApplication.SamplesCS.PivotGrid
    Public Partial Class FeaturesQueryabledataproviderQueryableGroupFiltering
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub
        Private Sub Test1()
            ' >> radpivotgrid-features-queryabledataprovider-queryable-group-filtering-block_2-vb
            Dim shipCountryGroupDescription = New QueryableDoubleGroupDescription()
            shipCountryGroupDescription.PropertyName = "ShipCountry"
            Dim labelGroupFilter = New LabelGroupFilter()
            Dim textCondition = New TextCondition()
            textCondition.Comparison = TextComparison.Contains
            textCondition.Pattern = "C"
            labelGroupFilter.Condition = textCondition
            shipCountryGroupDescription.GroupFilter = labelGroupFilter
            ' << radpivotgrid-features-queryabledataprovider-queryable-group-filtering-block_2-vb
        End Sub
        Private Sub Test2()
            ' >> radpivotgrid-features-queryabledataprovider-queryable-group-filtering-block_4-vb
            Dim shipCountryGroupDescription = New QueryablePropertyGroupDescription()
            shipCountryGroupDescription.PropertyName = "ShipCountry"

            Dim textCondition = New TextCondition()
            textCondition.Comparison = TextComparison.Contains
            textCondition.Pattern = "n"

            Dim distinctCondition = New SetCondition()
            distinctCondition.Comparison = SetComparison.Includes
            distinctCondition.Items.Add("Brazil")
            distinctCondition.Items.Add("Canada")
            distinctCondition.Items.Add("Denmark")

            Dim itemsFilterCondition = New ItemsFilterCondition()
            itemsFilterCondition.Condition = textCondition
            itemsFilterCondition.DistinctCondition = distinctCondition

            Dim labelGroupFilter = New LabelGroupFilter()
            labelGroupFilter.Condition = itemsFilterCondition
            shipCountryGroupDescription.GroupFilter = labelGroupFilter
            ' << radpivotgrid-features-queryabledataprovider-queryable-group-filtering-block_4-vb
        End Sub
        Private Sub Test3()
            ' >> radpivotgrid-features-queryabledataprovider-queryable-group-filtering-block_6-vb
            Dim shipCountryGroupDescription = New QueryablePropertyGroupDescription()
            shipCountryGroupDescription.PropertyName = "ShipCountry"
            Dim intervalCondition = New IntervalCondition()
            intervalCondition.Condition = IntervalComparison.IsBetween
            intervalCondition.From = 50
            intervalCondition.To = 70

            Dim valueGroupFilter = New ValueGroupFilter()
            valueGroupFilter.AggregateIndex = 0
            valueGroupFilter.Condition = intervalCondition
            shipCountryGroupDescription.GroupFilter = valueGroupFilter
            ' << radpivotgrid-features-queryabledataprovider-queryable-group-filtering-block_6-vb
        End Sub
        Private Sub Test4()
            ' >> radpivotgrid-features-queryabledataprovider-queryable-group-filtering-block_8-vb
            Dim shipCountryGroupDescription = New QueryablePropertyGroupDescription()
            shipCountryGroupDescription.PropertyName = "ShipCountry"
            Dim countFilter = New GroupsCountFilter()
            countFilter.AggregateIndex = 0
            countFilter.Count = 4
            countFilter.Selection = SortedListSelection.Top
            shipCountryGroupDescription.GroupFilter = countFilter
            ' << radpivotgrid-features-queryabledataprovider-queryable-group-filtering-block_8-vb
        End Sub
    End Class
End Namespace
