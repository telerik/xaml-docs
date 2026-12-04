using System.Windows;
using Telerik.Windows.Controls;
using WpfApplication.SamplesCS.DataFilter;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class GettingStartedWorkingWithData : Window
    {
        private RadGridView gridView = new RadGridView();

        public GettingStartedWorkingWithData()
        {
            this.InitializeComponent();
            
            // >> radgridview-getting-started-working-with-data-example_1_setting_radgridview_s_itemssource-cs
            this.gridView.ItemsSource = SampleData.GetData();
            // << radgridview-getting-started-working-with-data-example_1_setting_radgridview_s_itemssource-cs
        }
    }
}