Imports System.Windows
Imports Telerik.Pivot.Core
Imports Telerik.Pivot.Core.Filtering

Namespace WpfApplication.SamplesCS.PivotGrid
    Public Partial Class FeaturesLocaldatasourceproviderFiltering
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub LabelFilterExample()
            ' >> radpivotgrid-features-localdatasourceprovider-filtering-block_2-vb
            Dim dateTimeGroupDescription As DateTimeGroupDescription = New DateTimeGroupDescription()
            dateTimeGroupDescription.PropertyName = "Date"
            dateTimeGroupDescription.Step = DateTimeStep.Month
            Dim labelFilter As LabelGroupFilter = New LabelGroupFilter()
            Dim textCondition As TextCondition = New TextCondition()
            textCondition.Pattern = "Pe"
            textCondition.Comparison = TextComparison.BeginsWith
            labelFilter.Condition = textCondition
            dateTimeGroupDescription.GroupFilter = labelFilter
            ' << radpivotgrid-features-localdatasourceprovider-filtering-block_2-vb
        End Sub

        Private Sub ItemsFilterConditionExample()
            ' >> radpivotgrid-features-localdatasourceprovider-filtering-block_4-vb
            Dim propertyGroupDescription As PropertyGroupDescription = New PropertyGroupDescription()
            propertyGroupDescription.PropertyName = "Name"

            Dim labelFilter = New LabelGroupFilter()
            Dim textCondition = New TextCondition()
            textCondition.Pattern = "c"
            textCondition.Comparison = TextComparison.Contains

            Dim setCondition = New SetCondition()
            setCondition.Comparison = SetComparison.Includes
            setCondition.Items.Add("Pen")
            setCondition.Items.Add("Pencil")

            Dim itemsFilterCondition = New ItemsFilterCondition()
            itemsFilterCondition.Condition = textCondition
            itemsFilterCondition.DistinctCondition = setCondition

            labelFilter.Condition = itemsFilterCondition
            propertyGroupDescription.GroupFilter = labelFilter
            ' << radpivotgrid-features-localdatasourceprovider-filtering-block_4-vb
        End Sub

        Private Sub ValueFilterExample()
            ' >> radpivotgrid-features-localdatasourceprovider-filtering-block_6-vb
            Dim dateTimeGroupDescription As DateTimeGroupDescription = New DateTimeGroupDescription()
            dateTimeGroupDescription.PropertyName = "Date"
            dateTimeGroupDescription.Step = DateTimeStep.Month
            Dim intervalCondition As IntervalCondition = New IntervalCondition()
            intervalCondition.Condition = IntervalComparison.IsBetween
            intervalCondition.From = "13"
            intervalCondition.To = "15"
            Dim valueGroupFilter As ValueGroupFilter = New ValueGroupFilter()
            valueGroupFilter.Condition = intervalCondition
            valueGroupFilter.AggregateIndex = 0
            dateTimeGroupDescription.GroupFilter = valueGroupFilter
            ' << radpivotgrid-features-localdatasourceprovider-filtering-block_6-vb
        End Sub

        Private Sub GroupsCountFilterExample()
            ' >> radpivotgrid-features-localdatasourceprovider-filtering-block_8-vb
            Dim dateTimeGroupDescription As DateTimeGroupDescription = New DateTimeGroupDescription()
            dateTimeGroupDescription.PropertyName = "Date"
            dateTimeGroupDescription.Step = DateTimeStep.Month
            Dim countFilter As GroupsCountFilter = New GroupsCountFilter()
            countFilter.Count = 4
            countFilter.Selection = SortedListSelection.Top
            countFilter.AggregateIndex = 0
            dateTimeGroupDescription.GroupFilter = countFilter
            ' << radpivotgrid-features-localdatasourceprovider-filtering-block_8-vb
        End Sub

    End Class
End Namespace
