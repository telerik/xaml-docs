using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.PivotGrid
{
    public partial class FeaturesColumnResizing : Window
    {
        public FeaturesColumnResizing()
        {
            this.InitializeComponent();
            // >> radpivotgrid-features-column-resizing-block_2-cs
            this.pivotGrid.CanUserResizeColumns = true;
            // << radpivotgrid-features-column-resizing-block_2-cs

            // >> radpivotgrid-features-column-resizing-block_4-cs
            this.pivotGrid.MinimumResizeWidth = 50;
            this.pivotGrid.MaximumResizeWidth = 150;
            // << radpivotgrid-features-column-resizing-block_4-cs
        }



    }
}