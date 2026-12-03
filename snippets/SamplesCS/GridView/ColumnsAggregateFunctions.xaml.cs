using System.Windows;
using Telerik.Windows.Controls;
using Telerik.Windows.Data;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class ColumnsAggregateFunctions : Window
    {
        public ColumnsAggregateFunctions()
        {
            this.InitializeComponent();


            // >> radgridview-columns-aggregate-functions-example_2_populating_the_aggregatefunctions_collection_in_code-cs
            var countFunction = new CountFunction() { Caption = "Number of clubs: " };
            var maxCapacityFunction = new MaxFunction() { Caption = "Maximum capacity: ", SourceField = "StadiumCapacity" };
            var column = this.clubsGrid.Columns["Name"];
            column.AggregateFunctions.Add(countFunction);
            column.AggregateFunctions.Add(maxCapacityFunction);
            // << radgridview-columns-aggregate-functions-example_2_populating_the_aggregatefunctions_collection_in_code-cs
        }


        // >> radgridview-columns-aggregate-functions-example_3_configuring_column_on_autogeneratingcolumn-cs
        private void clubsGrid_AutoGeneratingColumn(object sender, GridViewAutoGeneratingColumnEventArgs e)
        {
            var dataColumn = e.Column as GridViewBoundColumnBase;
            if (dataColumn.DataMemberBinding.Path.Path == "Name")
            {
                var countFunction = new CountFunction() { Caption = "Number of clubs: " };
                e.Column.AggregateFunctions.Add(countFunction);
            }
        }
        // << radgridview-columns-aggregate-functions-example_3_configuring_column_on_autogeneratingcolumn-cs

        private RadGridView radGridView;

        // >> radgridview-columns-aggregate-functions-example_5_invoke_calculateaggregates_method-cs

        private void Button1_Click(object sender, RoutedEventArgs e)
        {
            this.radGridView.CalculateAggregates();
        }
        // << radgridview-columns-aggregate-functions-example_5_invoke_calculateaggregates_method-cs

        // >> radgridview-columns-aggregate-functions-example_7_adding_a_default_aggregatefunction-cs
        public class MyColumn : GridViewDataColumn
        {
            public MyColumn()
            {

            }

            public override void EndInit()
            {
                this.AggregateFunctions.Add(new SumFunction());

                base.EndInit();
            }
        }
        // << radgridview-columns-aggregate-functions-example_7_adding_a_default_aggregatefunction-cs
    }
}