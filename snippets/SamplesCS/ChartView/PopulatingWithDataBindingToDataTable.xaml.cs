using System;
using Telerik.Charting;
using System.Windows;
using System.Data;
using Telerik.Windows.Controls;

namespace WpfApplication.SamplesCS.ChartView
{
    public partial class PopulatingWithDataBindingToDataTable : Window
    {
        public PopulatingWithDataBindingToDataTable()
        {
            this.InitializeComponent();
            // >> radchartview-populating-with-data-binding-to-data-table-block_2-cs
            DataTable dt = new DataTable();
            dt.Columns.Add("Expected", typeof(double));
            dt.Columns.Add("Actual", typeof(double));
            dt.Columns.Add("Month", typeof(DateTime));

            dt.Rows.Add(30, 28, new DateTime(2013, 1, 1));
            dt.Rows.Add(45, 32, new DateTime(2013, 3, 1));
            dt.Rows.Add(5, 23, new DateTime(2013, 5, 1));
            dt.Rows.Add(10, 7, new DateTime(2013, 7, 1));
            dt.Rows.Add(3, 2, new DateTime(2013, 11, 1));
            dt.Rows.Add(7, 10, new DateTime(2013, 12, 1));

            this.DataContext = dt.Rows;
            // << radchartview-populating-with-data-binding-to-data-table-block_2-cs

            // >> radchartview-populating-with-data-binding-to-data-table-block_3-cs
            this.barSeries1.ValueBinding = new Telerik.Windows.Controls.ChartView.GenericDataPointBinding<DataRow, double>()
            {
                ValueSelector = row => (double)row["Actual"]
            };

            this.barSeries1.CategoryBinding = new Telerik.Windows.Controls.ChartView.GenericDataPointBinding<DataRow, DateTime>()
            {
                ValueSelector = row => (DateTime)row["Month"]
            };

            this.barSeries2.ValueBinding = new Telerik.Windows.Controls.ChartView.GenericDataPointBinding<DataRow, double>()
            {
                ValueSelector = row => (double)row["Expected"]
            };

            this.barSeries2.CategoryBinding = new Telerik.Windows.Controls.ChartView.GenericDataPointBinding<DataRow, DateTime>()
            {
                ValueSelector = row => (DateTime)row["Month"]
            };
            // << radchartview-populating-with-data-binding-to-data-table-block_3-cs
        }




    }
}