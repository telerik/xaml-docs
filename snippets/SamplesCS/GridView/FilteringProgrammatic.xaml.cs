using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using Telerik.Windows.Controls;
using Telerik.Windows.Data;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class FilteringProgrammatic : Window
    {
        private RadGridView radGridView;

        public FilteringProgrammatic()
        {
            this.InitializeComponent();

            var people = new List<Person>();

            // >> radgridview-filtering-programmatic-example_1_filtering_single_column_programmatically-cs
            Telerik.Windows.Controls.GridViewColumn countryColumn = this.radGridView.Columns["Country"];
            Telerik.Windows.Controls.GridView.IColumnFilterDescriptor countryFilter = countryColumn.ColumnFilterDescriptor;

            // Suspend the notifications to avoid multiple data engine updates
            countryFilter.SuspendNotifications();

            // This is the same as the end user selecting a distinct value through the UI.
            countryFilter.DistinctFilter.AddDistinctValue("Poland");
            countryFilter.DistinctFilter.AddDistinctValue("Spain");
            countryFilter.DistinctFilter.AddDistinctValue("Uzbekistan");
            countryFilter.DistinctFilter.AddDistinctValue("Netherlands");
            countryFilter.DistinctFilter.AddDistinctValue("Austria");
            countryFilter.DistinctFilter.AddDistinctValue("Finland");
            countryFilter.DistinctFilter.AddDistinctValue("Pakistan");

            // This is the same as the end user configuring the upper field filter.
            countryFilter.FieldFilter.Filter1.Operator = Telerik.Windows.Data.FilterOperator.Contains;
            countryFilter.FieldFilter.Filter1.Value = "land";
            countryFilter.FieldFilter.Filter1.IsCaseSensitive = true;

            // This is the same as the end user changing the logical operator between the two field filters.
            countryFilter.FieldFilter.LogicalOperator = Telerik.Windows.Data.FilterCompositionLogicalOperator.Or;

            // This is the same as the end user configuring the lower field filter.
            countryFilter.FieldFilter.Filter2.Operator = Telerik.Windows.Data.FilterOperator.Contains;
            countryFilter.FieldFilter.Filter2.Value = "stan";
            countryFilter.FieldFilter.Filter2.IsCaseSensitive = true;

            // Resume the notifications to force the data engine to update the filter.
            countryFilter.ResumeNotifications();
            // << radgridview-filtering-programmatic-example_1_filtering_single_column_programmatically-cs

            // >> radgridview-filtering-programmatic-example_2_filtering_multiple_columns_programmatically-cs
            this.radGridView.FilterDescriptors.SuspendNotifications();
            // ... filter as many columns as you wish here...
            this.radGridView.FilterDescriptors.ResumeNotifications();
            // << radgridview-filtering-programmatic-example_2_filtering_multiple_columns_programmatically-cs

            // >> radgridview-filtering-programmatic-example_3_clearing_multiple_column_filters-cs
            this.radGridView.FilterDescriptors.SuspendNotifications();
            foreach (Telerik.Windows.Controls.GridViewColumn column in this.radGridView.Columns)
            {
                column.ClearFilters();
            }
            this.radGridView.FilterDescriptors.ResumeNotifications();
            // << radgridview-filtering-programmatic-example_3_clearing_multiple_column_filters-cs

            // >> radgridview-filtering-programmatic-example_4_a_custom_filterdescriptor-cs
            // Give me all people that are named John.
            Telerik.Windows.Data.FilterDescriptor fd = new Telerik.Windows.Data.FilterDescriptor();
            fd.Member = "FirstName";
            fd.Operator = Telerik.Windows.Data.FilterOperator.IsEqualTo;
            fd.Value = "John";
            fd.IsCaseSensitive = true;
            // In most cases the data engine will discover this automatically so you do not need to set it.
            fd.MemberType = typeof(string);
            // << radgridview-filtering-programmatic-example_4_a_custom_filterdescriptor-cs

            // >> radgridview-filtering-programmatic-example_5_the_generated_linq_expression-cs
            people.Where(person => person.Name == "John");
            // << radgridview-filtering-programmatic-example_5_the_generated_linq_expression-cs

            // >> radgridview-filtering-programmatic-example_6_setting_the_culture_of_a_filterdescriptor-cs
            FilterDescriptor descriptor
                          = new FilterDescriptor("Name", FilterOperator.IsNotEqualTo, "Liverpool", new CultureInfo("fr-FR"));
            // << radgridview-filtering-programmatic-example_6_setting_the_culture_of_a_filterdescriptor-cs

            // >> radgridview-filtering-programmatic-example_7_creating_a_compositefilterdescriptor-cs
            Telerik.Windows.Data.FilterDescriptor olderThan18Filter = new Telerik.Windows.Data.FilterDescriptor("Age", Telerik.Windows.Data.FilterOperator.IsGreaterThanOrEqualTo, 18);
            Telerik.Windows.Data.FilterDescriptor youngerThan60Filter = new Telerik.Windows.Data.FilterDescriptor("Age", Telerik.Windows.Data.FilterOperator.IsLessThan, 60);

            Telerik.Windows.Data.CompositeFilterDescriptor ageFilter = new Telerik.Windows.Data.CompositeFilterDescriptor();
            ageFilter.FilterDescriptors.Add(olderThan18Filter);
            ageFilter.FilterDescriptors.Add(youngerThan60Filter);
            ageFilter.LogicalOperator = Telerik.Windows.Data.FilterCompositionLogicalOperator.And;

            Telerik.Windows.Data.FilterDescriptor liveInSpainFilter = new Telerik.Windows.Data.FilterDescriptor("Country", Telerik.Windows.Data.FilterOperator.IsEqualTo, "Spain");

            Telerik.Windows.Data.CompositeFilterDescriptor mainFilter = new Telerik.Windows.Data.CompositeFilterDescriptor();
            mainFilter.FilterDescriptors.Add(ageFilter);
            mainFilter.FilterDescriptors.Add(liveInSpainFilter);
            mainFilter.LogicalOperator = Telerik.Windows.Data.FilterCompositionLogicalOperator.And;


            this.radGridView.FilterDescriptors.Add(mainFilter);
            // << radgridview-filtering-programmatic-example_7_creating_a_compositefilterdescriptor-cs

            // >> radgridview-filtering-programmatic-example_8_the_generated_linq_expression-cs
            people.Where(person => (person.Country == "Spain" && (person.Age >= 18 && person.Age < 60)));
            // << radgridview-filtering-programmatic-example_8_the_generated_linq_expression-cs
        }
    }
}