using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class ColumnsColumnsWidth : Window
    {
        public ColumnsColumnsWidth()
        {
            this.InitializeComponent();
        }

        // >> radgridview-columns-columns-width-block_2-cs
        this.clubsGrid.ColumnWidth = new Telerik.Windows.Controls.GridViewLength(1, Telerik.Windows.Controls.GridViewLengthUnitType.Star);
        // << radgridview-columns-columns-width-block_2-cs

        // >> radgridview-columns-columns-width-block_4-cs
        this.clubsGrid.Columns[0].Width = Telerik.Windows.Controls.GridViewLength.Auto;	
        // << radgridview-columns-columns-width-block_4-cs
    }
}