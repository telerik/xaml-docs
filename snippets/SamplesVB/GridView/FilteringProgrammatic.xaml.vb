Imports System.Collections.Generic
Imports System.Globalization
Imports System.Linq
Imports System.Windows
Imports Telerik.Windows.Controls
Imports Telerik.Windows.Data

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class FilteringProgrammatic
        Inherits Window
        Private radGridView As RadGridView

        Public Sub New()
            Me.InitializeComponent()

            Dim people = New List(Of Person)()

            ' >> radgridview-filtering-programmatic-example_1_filtering_single_column_programmatically-vb
            Dim countryColumn = radGridView.Columns("Country")
            Dim countryFilter = countryColumn.ColumnFilterDescriptor

            ' Suspend the notifications to avoid multiple data engine updates
            countryFilter.SuspendNotifications()

            ' This is the same as the end user selecting a distinct value through the UI.
            countryFilter.DistinctFilter.AddDistinctValue("Poland")
            countryFilter.DistinctFilter.AddDistinctValue("Spain")
            countryFilter.DistinctFilter.AddDistinctValue("Uzbekistan")
            countryFilter.DistinctFilter.AddDistinctValue("Netherlands")
            countryFilter.DistinctFilter.AddDistinctValue("Austria")
            countryFilter.DistinctFilter.AddDistinctValue("Finland")
            countryFilter.DistinctFilter.AddDistinctValue("Pakistan")

            ' This is the same as the end user configuring the upper field filter.
            countryFilter.FieldFilter.Filter1.Operator = FilterOperator.Contains
            countryFilter.FieldFilter.Filter1.Value = "land"
            countryFilter.FieldFilter.Filter1.IsCaseSensitive = True

            ' This is the same as the end user changing the logical operator between the two field filters.
            countryFilter.FieldFilter.LogicalOperator = FilterCompositionLogicalOperator.Or

            ' This is the same as the end user configuring the lower field filter.
            countryFilter.FieldFilter.Filter2.Operator = FilterOperator.Contains
            countryFilter.FieldFilter.Filter2.Value = "stan"
            countryFilter.FieldFilter.Filter2.IsCaseSensitive = True

            ' Resume the notifications to force the data engine to update the filter.
            countryFilter.ResumeNotifications()
            ' << radgridview-filtering-programmatic-example_1_filtering_single_column_programmatically-vb

            ' >> radgridview-filtering-programmatic-example_2_filtering_multiple_columns_programmatically-vb
            radGridView.FilterDescriptors.SuspendNotifications()
            ' ... filter as many columns as you wish here...
            radGridView.FilterDescriptors.ResumeNotifications()
            ' << radgridview-filtering-programmatic-example_2_filtering_multiple_columns_programmatically-vb

            ' >> radgridview-filtering-programmatic-example_3_clearing_multiple_column_filters-vb
            radGridView.FilterDescriptors.SuspendNotifications()
            For Each column In radGridView.Columns
                column.ClearFilters()
            Next
            radGridView.FilterDescriptors.ResumeNotifications()
            ' << radgridview-filtering-programmatic-example_3_clearing_multiple_column_filters-vb

            ' >> radgridview-filtering-programmatic-example_4_a_custom_filterdescriptor-vb
            ' Give me all people that are named John.
            Dim fd As FilterDescriptor = New FilterDescriptor()
            fd.Member = "FirstName"
            fd.Operator = FilterOperator.IsEqualTo
            fd.Value = "John"
            fd.IsCaseSensitive = True
            ' In most cases the data engine will discover this automatically so you do not need to set it.
            fd.MemberType = GetType(String)
            ' << radgridview-filtering-programmatic-example_4_a_custom_filterdescriptor-vb

            ' >> radgridview-filtering-programmatic-example_5_the_generated_linq_expression-vb
            people.Where(Function(person) Equals(person.Name, "John"))
            ' << radgridview-filtering-programmatic-example_5_the_generated_linq_expression-vb

            ' >> radgridview-filtering-programmatic-example_6_setting_the_culture_of_a_filterdescriptor-vb
            Dim descriptor As FilterDescriptor = New FilterDescriptor("Name", FilterOperator.IsNotEqualTo, "Liverpool", New CultureInfo("fr-FR"))
            ' << radgridview-filtering-programmatic-example_6_setting_the_culture_of_a_filterdescriptor-vb

            ' >> radgridview-filtering-programmatic-example_7_creating_a_compositefilterdescriptor-vb
            Dim olderThan18Filter As FilterDescriptor = New FilterDescriptor("Age", FilterOperator.IsGreaterThanOrEqualTo, 18)
            Dim youngerThan60Filter As FilterDescriptor = New FilterDescriptor("Age", FilterOperator.IsLessThan, 60)

            Dim ageFilter As CompositeFilterDescriptor = New CompositeFilterDescriptor()
            ageFilter.FilterDescriptors.Add(olderThan18Filter)
            ageFilter.FilterDescriptors.Add(youngerThan60Filter)
            ageFilter.LogicalOperator = FilterCompositionLogicalOperator.And

            Dim liveInSpainFilter As FilterDescriptor = New FilterDescriptor("Country", FilterOperator.IsEqualTo, "Spain")

            Dim mainFilter As CompositeFilterDescriptor = New CompositeFilterDescriptor()
            mainFilter.FilterDescriptors.Add(ageFilter)
            mainFilter.FilterDescriptors.Add(liveInSpainFilter)
            mainFilter.LogicalOperator = FilterCompositionLogicalOperator.And


            radGridView.FilterDescriptors.Add(mainFilter)
            ' << radgridview-filtering-programmatic-example_7_creating_a_compositefilterdescriptor-vb

            ' >> radgridview-filtering-programmatic-example_8_the_generated_linq_expression-vb
            people.Where(Function(person) Equals(person.Country, "Spain") AndAlso person.Age >= 18 AndAlso person.Age < 60)
            ' << radgridview-filtering-programmatic-example_8_the_generated_linq_expression-vb
        End Sub
    End Class
End Namespace
