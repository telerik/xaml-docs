using System.Windows;
using System.Windows.Data;
using Telerik.Pivot.Core;
using Telerik.Windows.Controls;

namespace WpfApplication.SamplesCS.PivotGrid
{
    public partial class FeaturesLayouts : Window
    {
        public FeaturesLayouts()
        {
            this.InitializeComponent();
            // >> radpivotgrid-features-layouts-block_2-cs
            RadPivotGrid pivot = new RadPivotGrid();
            pivot.HorizontalLayout = PivotLayoutType.Outline;
            pivot.VerticalLayout = PivotLayoutType.Compact;
            // << radpivotgrid-features-layouts-block_2-cs
            LocalDataSourceProvider dataSourceProvider = new LocalDataSourceProvider();
            // >> radpivotgrid-features-layouts-block_4-cs
            dataSourceProvider.RowGroupDescriptions.Add(new Telerik.Pivot.Core.PropertyGroupDescription() { PropertyName = "Product" });
            dataSourceProvider.RowGroupDescriptions.Add(new DateTimeGroupDescription() { PropertyName = "Date", Step = DateTimeStep.Month, AutoShowSubTotals = false });
            // << radpivotgrid-features-layouts-block_4-cs
        }





    }
}