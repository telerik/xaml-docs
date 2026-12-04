using Telerik.Windows.Controls;
using System.Windows;
using Microsoft.Identity.Client;
using Telerik.Windows.Data;
using System.ComponentModel;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class GroupingAggregates : Window
    {
        public GroupingAggregates()
        {
            this.InitializeComponent();

            // >> radgridview-grouping-aggregates-example_2_defining_a_groupdescriptor_with_aggregatefunction_programmatically-cs
            CountFunction f = new CountFunction();
            f.Caption = "Entries Count: ";
            GroupDescriptor countryDescriptor = new GroupDescriptor();
            countryDescriptor.Member = "Country";
            countryDescriptor.SortDirection = ListSortDirection.Ascending;
            countryDescriptor.AggregateFunctions.Add(f);
            this.radGridView.GroupDescriptors.Add(countryDescriptor);
            // << radgridview-grouping-aggregates-example_2_defining_a_groupdescriptor_with_aggregatefunction_programmatically-cs
        }

        public void DummyMethod()
        {
            // >> radgridview-grouping-aggregates-example_4_defining_a_groupdescriptor_with_multiple_aggregatefunctions_programmatically-cs
            CountFunction f = new CountFunction();
            f.Caption = "Entries Count: ";
            FirstFunction f1 = new FirstFunction();
            f.Caption = "FirstEntry: ";
            GroupDescriptor countryDescriptor = new GroupDescriptor();
            countryDescriptor.Member = "Country";
            countryDescriptor.SortDirection = ListSortDirection.Ascending;
            countryDescriptor.AggregateFunctions.Add(f);
            countryDescriptor.AggregateFunctions.Add(f1);
            this.radGridView.GroupDescriptors.Add(countryDescriptor);
            // << radgridview-grouping-aggregates-example_4_defining_a_groupdescriptor_with_multiple_aggregatefunctions_programmatically-cs
        }
    }
}