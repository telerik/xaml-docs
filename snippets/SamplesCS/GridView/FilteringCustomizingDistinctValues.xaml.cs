using Telerik.Windows.Controls;
using System.Windows;
using System;
using System.Collections.Generic;
using System.Linq;
using Telerik.Windows.Data;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class FilteringCustomizingDistinctValues : Window
    {
        public FilteringCustomizingDistinctValues()
        {
            this.InitializeComponent();
        }

        // >> radgridview-filtering-customizing-distinct-values-setting_up_the_distinct_filter_to_show_case_insensitive_values-cs
        private void RadGridView_Filtered(object sender, Telerik.Windows.Controls.GridView.GridViewFilteredEventArgs e)
        {
            IEnumerable<OperatorValueFilterDescriptorBase> descriptors = e.ColumnFilterDescriptor.DistinctFilter.FilterDescriptors;
            foreach (OperatorValueFilterDescriptorBase descriptor in descriptors)
            {
                descriptor.IsCaseSensitive = false;
            }
        }

        private void RadGridView_DistinctValuesLoading(object sender, Telerik.Windows.Controls.GridView.GridViewDistinctValuesLoadingEventArgs e)
        {
            var gridView = (RadGridView)sender;
            e.ItemsSource = gridView.GetDistinctValues(e.Column, false).OfType<string>().Select(x => x.ToLower()).Distinct();
        }
        // << radgridview-filtering-customizing-distinct-values-setting_up_the_distinct_filter_to_show_case_insensitive_values-cs

        // >> radgridview-filtering-customizing-distinct-values-creating_a_custom_column_and_overridding_the_filteringdisplayfunc-cs
        public class CustomGridViewDataColumn : GridViewDataColumn
        {
            private Func<object, object> filteringDisplayFunc;

            public CustomGridViewDataColumn()
            {
                this.filteringDisplayFunc = GetDistinctValueDisplayObject;
            }

            private object GetDistinctValueDisplayObject(object arg)
            {
                // the "arg" object is the raw data value of the cell 
                bool isEmployed = (bool)arg;
                return isEmployed ? "Is employed" : "Is not employed";

                // you can return also a UIElement here if you need more custom visualization
            }

            protected override Func<object, object> FilteringDisplayFunc
            {
                get { return filteringDisplayFunc; }
            }
        }
        // << radgridview-filtering-customizing-distinct-values-creating_a_custom_column_and_overridding_the_filteringdisplayfunc-cs

        public class DummyClass1
        {
            // >> radgridview-filtering-customizing-distinct-values-using_the_distinctvaluesloading_event-cs
            private void RadGridView_DistinctValuesLoading(object sender, Telerik.Windows.Controls.GridView.GridViewDistinctValuesLoadingEventArgs e)
            {
                e.ItemsSource = new List<string>() { "Value 1", "Value 2", "Value 3" };
            }
            // << radgridview-filtering-customizing-distinct-values-using_the_distinctvaluesloading_event-cs
        }

        public class DummyClass2
        {
            // >> radgridview-filtering-customizing-distinct-values-using_the_second_overload_of_the_getdistinctvalues_method_to_change_the_default_distinct_values_limit-cs
            private void RadGridView_DistinctValuesLoading(object sender, Telerik.Windows.Controls.GridView.GridViewDistinctValuesLoadingEventArgs e)
            {
                var gridView = (RadGridView)sender;
                bool shouldIncludeFilteredOutItems = false;

                // this call will return the first 15 distinct values regardless of their actual count in the data source
                e.ItemsSource = gridView.GetDistinctValues(e.Column, shouldIncludeFilteredOutItems, 15);
            }
            // << radgridview-filtering-customizing-distinct-values-using_the_second_overload_of_the_getdistinctvalues_method_to_change_the_default_distinct_values_limit-cs
        }

        public class DummyClass3
        {
            // >> radgridview-filtering-customizing-distinct-values-using_the_default_overload_of_the_getdistinctvalues_method-cs
            private void RadGridView_DistinctValuesLoading(object sender, Telerik.Windows.Controls.GridView.GridViewDistinctValuesLoadingEventArgs e)
            {
                var gridView = (RadGridView)sender;
                bool shouldIncludeFilteredOutItems = false;

                // this call will return the first 1000 distinct values regardless of their actual count in the data source
                e.ItemsSource = gridView.GetDistinctValues(e.Column, shouldIncludeFilteredOutItems);
            }
            // << radgridview-filtering-customizing-distinct-values-using_the_default_overload_of_the_getdistinctvalues_method-cs
        }
    }


    
}