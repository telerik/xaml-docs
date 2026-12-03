using System.Windows;
using Telerik.Pivot.Core;
using Telerik.Windows.Controls;

namespace WpfApplication.SamplesCS.PivotGrid
{
    public partial class FeaturesLocaldatasourceproviderDoublegroupdescription : Window
    {
        public FeaturesLocaldatasourceproviderDoublegroupdescription()
        {
            this.InitializeComponent();
            // >> radpivotgrid-features-localdatasourceprovider-doublegroupdescription-block_2-cs
            DoubleGroupDescription doubleGroupDescription1 = new DoubleGroupDescription();
            doubleGroupDescription1.PropertyName = "Quantity";

            DoubleGroupDescription doubleGroupDescription2 = new DoubleGroupDescription();
            doubleGroupDescription2.PropertyName = "Quantity";
            doubleGroupDescription2.Step = 200;

            var dataProvider = new LocalDataSourceProvider();
            dataProvider.ColumnGroupDescriptions.Add(doubleGroupDescription1);
            dataProvider.ColumnGroupDescriptions.Add(doubleGroupDescription2);
            // << radpivotgrid-features-localdatasourceprovider-doublegroupdescription-block_2-cs
        }



    }
}