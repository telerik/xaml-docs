using Telerik.Windows.Controls;
using System.Windows;
using System.Windows.Input;
using Telerik.Windows.Controls.Pivot;
using Telerik.Pivot.Core;
using Telerik.Pivot.Core.DrillDown;
using System;
using System.Linq;

namespace WpfApplication.SamplesCS.PivotGrid
{
    public partial class FeaturesLocaldatasourceproviderDrilldown : Window
    {
        public FeaturesLocaldatasourceproviderDrilldown()
        {
            this.InitializeComponent();
        }

        // >> radpivotgrid-features-localdatasourceprovider-drilldown-block_1-cs
        private void pivotGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            var pivotGrid = sender as RadPivotGrid;
            if (pivotGrid != null)
            {
                var cellData = (e.OriginalSource as FrameworkElement).DataContext as CellData;
                if (cellData != null)
                {
                    var cellAggregateValue = cellData.Data as CellAggregateValue;
                    var localProvider = pivotGrid.DataProvider as LocalDataSourceProvider;
                    if (localProvider != null)
                    {
                        localProvider.GetUnderlyingData(cellAggregateValue.RowGroup, cellAggregateValue.ColumnGroup);
                    }
                }
            }
        }
        // << radpivotgrid-features-localdatasourceprovider-drilldown-block_1-cs
        RadGridView underlyingDataGridView;
        string errorText;
        // >> radpivotgrid-features-localdatasourceprovider-drilldown-block_2-cs
        private void dataProvider_GetUnderlyingDataCompleted(object sender, DrillDownCompletedEventArgs e)
        {
            Dispatcher.BeginInvoke(new Action(() =>
            {
                if (e.InnerExceptions.Count() == 0)
                {
                    this.underlyingDataGridView.ItemsSource = e.Result;
                }
                else
                {
                    this.errorText = e.InnerExceptions.First().Message;
                }
            }));
        }
        // << radpivotgrid-features-localdatasourceprovider-drilldown-block_2-cs

    }
}