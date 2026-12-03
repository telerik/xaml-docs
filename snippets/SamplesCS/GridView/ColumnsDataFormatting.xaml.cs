using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class ColumnsDataFormatting : Window
    {
        private RadGridView radGridView;

        public ColumnsDataFormatting()
        {
            this.InitializeComponent();

            // >> radgridview-columns-data-formatting-example_1_set_dataformatstring_property_of_datetime_column-cs
            ((GridViewDataColumn)this.radGridView.Columns["OrderDate"]).DataFormatString = "{0:dd, MMM, yyyy}";
            // or
            ((GridViewDataColumn)this.radGridView.Columns["OrderDate"]).DataFormatString = "dd, MMM, yyyy";
            // << radgridview-columns-data-formatting-example_1_set_dataformatstring_property_of_datetime_column-cs
        }
    }
}