Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Collections.Generic

Namespace WpfApplication.SamplesCS.PivotGrid
    Public Partial Class FeaturesLocalization
        Inherits Window
        Public Sub New()
            ' >> radpivotgrid-features-localization-block_1-vb
            LocalizationManager.Manager = New CustomLocalizationManager()
            Me.InitializeComponent()
            ' << radpivotgrid-features-localization-block_1-vb            
        End Sub



        ' >> radpivotgrid-features-localization-block_2-vb
        Public Class CustomLocalizationManager
            Inherits LocalizationManager
            Private dictionary As IDictionary(Of String, String)

            Public Sub New()
                dictionary = New Dictionary(Of String, String)()

                dictionary("Pivot_Row") = "Row"
                dictionary("Pivot_Column") = "Column"
                dictionary("Pivot_Value") = "Value: {0}"

                dictionary("PivotFieldList_ShowItemsForWhichTheLabel") = "Show items for which the label"
                dictionary("PivotFieldList_And") = "and"
                dictionary("PivotFieldList_AscendingBy") = "Ascending (A to Z) by:"
                dictionary("PivotFieldList_BaseField") = "Base field:"
                dictionary("PivotFieldList_BaseItem") = "Base item:"
                dictionary("PivotFieldList_By") = "by:"
                dictionary("PivotFieldList_ChooseAggregateFunction") = "Choose the type of calculation that you want to use to summarize data from the selected field."
                dictionary("PivotFieldList_ChooseFieldsToAddToReport") = "Choose fields to add to report:"
                dictionary("PivotFieldList_ColumnLabels") = "Column Labels"
                dictionary("PivotFieldList_DeferLayoutUpdate") = "Defer Layout Update"
                dictionary("PivotFieldList_DescendingBy") = "Descending (Z to A) by:"
                dictionary("PivotFieldList_DragFieldsBetweenAreasBelow") = "Drag fields between areas below:"
                dictionary("PivotFieldList_Format") = "Format:"
                dictionary("PivotFieldList_GeneralFormat") = "General Format"
                dictionary("PivotFieldList_IgnoreCase") = "Ignore Case"
                dictionary("PivotFieldList_PleaseRefreshThePivot") = "Please refresh the pivot."
                dictionary("PivotFieldList_Refresh") = "Refresh"
                dictionary("PivotFieldList_ReportFilter") = "Report Filter"
                dictionary("PivotFieldList_RowLabels") = "Row Labels"
                dictionary("PivotFieldList_Search") = "Search"
                dictionary("PivotFieldList_NoResult") = "No Result"
                dictionary("PivotFieldList_SelectItem") = "Select Item"
                dictionary("PivotFieldList_Show") = "Show"
                dictionary("PivotFieldList_ShowItemsForWhich") = "PivotFieldList_ShowItemsForWhich"
                dictionary("PivotFieldList_ShowValuesAs") = "Show Values As"
                dictionary("PivotFieldList_SortOptions") = "Sort options"
                dictionary("PivotFieldList_StringFormatDescription") = "The format should identify the measurement type of the value. The format would be used for general computations such as Sum, Average, Min, Max and others."
                dictionary("PivotFieldList_SummarizeValuesBy") = "Summarize Values By"
                dictionary("PivotFieldList_TheActionRequiresMoreRecentInformation") = "The action requires more recent information."
                dictionary("PivotFieldList_Update") = "Update"
                dictionary("PivotFiledList_Values") = "Values"

                dictionary("Ok") = "Ok"
                dictionary("Cancel") = "Cancel"

                dictionary("PivotFieldList_SetSumAggregate") = "Sum"
                dictionary("PivotFieldList_SetCountAggregate") = "Count"
                dictionary("PivotFieldList_SetAverageAggregate") = "Average"
                dictionary("PivotFieldList_SetIndexTotalFormat") = "Index"
                dictionary("PivotFieldList_SetPercentOfGrandTotalFormat") = "% of Grand Total"
                dictionary("PivotFieldList_SortAtoZ") = "Sort A to Z"
                dictionary("PivotFieldList_SortZtoA") = "Sort Z to A"
                dictionary("PivotFieldList_MoreSortingOptions") = "More Sorting Options..."
                dictionary("PivotFieldList_LabelFilter") = "Label Filter"
                dictionary("PivotFieldList_ValueFilter") = "Value Filter"
                dictionary("PivotFieldList_TopTenFilter") = "Top 10 Filter"
                dictionary("PivotFieldList_ClearFilter") = "Clear Filter"
                dictionary("PivotFieldList_ShowEmptyGroups") = "Show Empty Groups"
                dictionary("PivotFieldList_ShowSubTotals ") = "Show Subtotals"
                dictionary("PivotFieldList_SelectItems") = "Select Items"
                dictionary("PivotFieldList_MoreAggregateOptions") = "More Aggregate Options..."
                dictionary("PivotFieldList_MoreCalculationOptions") = "More Calculation Options..."
                dictionary("PivotFieldList_ClearCalculations") = "Clear Calculations"
                dictionary("PivotFieldList_NumberFormat") = "Number Format"

                dictionary("Pivot_GrandTotal") = "Grand Total"
                dictionary("Pivot_Values") = "Values"
                dictionary("Pivot_Error") = "Error"
                dictionary("Pivot_TotalP0") = "Total {0}"
                dictionary("Pivot_P0Total") = "{0} Total"

                dictionary("Pivot_GroupP0AggregateP1") = "{0} {1}"

                dictionary("Pivot_AggregateP0ofP1") = "{0} of {1}"

                dictionary("Pivot_AggregateSum") = "Sum"
                dictionary("Pivot_AggregateCount") = "Count"
                dictionary("Pivot_AggregateAverage") = "Average"
                dictionary("Pivot_AggregateMin") = "Min"
                dictionary("Pivot_AggregateMax") = "Max"
                dictionary("Pivot_AggregateProduct") = "Product"
                dictionary("Pivot_AggregateVar") = "Var"
                dictionary("Pivot_AggregateVarP") = "VarP"
                dictionary("Pivot_AggregateStdDev") = "StdDev"
                dictionary("Pivot_AggregateStdDevP") = "StdDevP"
                dictionary("Pivot_HourGroup") = "{0} - Hour"
                dictionary("Pivot_MinuteGroup") = "{0} - Minute"
                dictionary("Pivot_MonthGroup") = "{0} - Month"
                dictionary("Pivot_QuarterGroup") = "{0} - Quarter"
                dictionary("Pivot_SecondGroup") = "{0} - Second"
                dictionary("Pivot_WeekGroup") = "{0} - Week"
                dictionary("Pivot_YearGroup") = "{0} - Year"
                dictionary("Pivot_DayGroup") = "{0} - Day"
                dictionary("PivotFieldList_PercentOfColumnTotal") = "% of Column Total"
                dictionary("PivotFieldList_PercentOfRowTotal") = "% of Row Total"
                dictionary("PivotFieldList_PercentOfGrandTotal") = "% of Grand Total"
                dictionary("PivotFieldList_NoCalculation") = "No Calculation"
                dictionary("PivotFieldList_DifferenceFrom") = "Difference From"
                dictionary("PivotFieldList_PercentDifferenceFrom") = "% Difference From"
                dictionary("PivotFieldList_PercentOf") = "% Of"
                dictionary("PivotFieldList_RankSmallestToLargest") = "Rank Smallest to Largest"
                dictionary("PivotFieldList_RankLargestToSmallest") = "Rank Largest to Smallest"
                dictionary("PivotFieldList_PercentRunningTotalIn") = "% Running Total In"
                dictionary("PivotFieldList_RunningTotalIn") = "Running Total In"
                dictionary("PivotFieldList_Index") = "Index"

                dictionary("PivotFieldList_RelativeToPrevious") = "(previous)"
                dictionary("PivotFieldList_RelativeToNext") = "(next)"

                dictionary("PivotFieldList_ConditionEquals") = "equals"
                dictionary("PivotFieldList_DoesNotEqual") = "does not equal"
                dictionary("PivotFieldList_IsGreaterThan") = "is greater than"
                dictionary("PivotFieldList_IsGreaterThanOrEqualTo") = "is greater than or equal to"
                dictionary("PivotFieldList_IsLessThan") = "is less than"
                dictionary("PivotFieldList_IsLessThanOrEqualTo") = "is less than or equal to"
                dictionary("PivotFieldList_BeginsWith") = "begins with"
                dictionary("PivotFieldList_DoesNotBeginWith") = "does not begin with"
                dictionary("PivotFieldList_EndsWith") = "ends with"
                dictionary("PivotFieldList_DoesNotEndWith") = "does not end with"
                dictionary("PivotFieldList_Contains") = "contains"
                dictionary("PivotFieldList_DoesNotContains") = "does not contain"
                dictionary("PivotFieldList_IsBetween") = "is between"
                dictionary("PivotFieldList_IsNotBetween") = "is not between"

                dictionary("PivotFieldList_SelectAll") = "(Select All)"

                dictionary("PivotFieldList_Top10Items") = "Items"
                dictionary("PivotFieldList_Top10Percent") = "Percent"
                dictionary("PivotFieldList_Top10Sum") = "Sum"

                dictionary("PivotFieldList_TopItems") = "Top"
                dictionary("PivotFieldList_BottomItems") = "Bottom"

                dictionary("PivotFieldList_FilterItemsP0") = "Fitler Items ({0})"
                dictionary("PivotFieldList_LabelFilterP0") = "Label Filter ({0})"
                dictionary("PivotFieldList_SortP0") = "Sort ({0})"
                dictionary("PivotFieldList_FormatCellsP0") = "Format Cells ({0})"
                dictionary("PivotFieldList_ValueSummarizationP0") = "Value Summarization ({0})"
                dictionary("PivotFieldList_Top10FilterP0") = "Top10 Filter ({0})"
                dictionary("PivotFieldList_ShowValuesAsP0") = "Show Values As ({0})"
                dictionary("PivotFieldList_ValueFilterP0") = "Value Filter ({0})"
                dictionary("PivotFieldList_Null") = "(null)"

                dictionary("Pivot_CalculatedFields") = "Calculated Fields"
                dictionary("PivotFieldList_ItemFilterConditionCaption") = "Show items with value that"
                dictionary("PivotFieldList_None") = "Data source order"
                dictionary("PivotFieldList_Sort_BySortKeys") = "by Sort Keys"
            End Sub

            Public Overrides Function GetStringOverride(key As String) As String
                Dim localized As String

                If dictionary.TryGetValue(key, localized) Then
                    Return localized
                Else
                    Return MyBase.GetStringOverride(key)
                End If
            End Function
        End Class
        ' << radpivotgrid-features-localization-block_2-vb

    End Class
End Namespace
