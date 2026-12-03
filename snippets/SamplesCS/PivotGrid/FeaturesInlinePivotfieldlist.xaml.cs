using System.Windows;
using Telerik.Windows.Controls;
using Telerik.Windows.Controls.FieldList;

namespace WpfApplication.SamplesCS.PivotGrid
{
    public partial class FeaturesInlinePivotfieldlist : Window
    {
        public FeaturesInlinePivotfieldlist()
        {
            this.InitializeComponent();
            // >> radpivotgrid-features-inline-pivotfieldlist-block_2-cs
            FieldListBehavior.SetShowInline(pivotGrid, true);
            // << radpivotgrid-features-inline-pivotfieldlist-block_2-cs
        }



    }
}