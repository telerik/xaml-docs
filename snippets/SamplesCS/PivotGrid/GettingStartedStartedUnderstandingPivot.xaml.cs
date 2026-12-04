using System.Windows;
using Telerik.Pivot.Core;
using Telerik.Windows.Controls;

namespace WpfApplication.SamplesCS.PivotGrid
{
    public partial class GettingStartedStartedUnderstandingPivot : Window
    {
        public GettingStartedStartedUnderstandingPivot()
        {
            this.InitializeComponent();
            // >> radpivotgrid-getting-started-started-understanding-pivot-block_2-cs
            var dataProvider = new LocalDataSourceProvider();
            dataProvider.AggregatesLevel = 0;
            dataProvider.AggregatesPosition = PivotAxis.Rows;
            // << radpivotgrid-getting-started-started-understanding-pivot-block_2-cs
        }



    }
}