using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Data;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class GroupingHowToGetAggregates : Window
    {
        private RadGridView radGridView;

        public GroupingHowToGetAggregates()
        {
            this.InitializeComponent();
        }

        // >> radgridview-grouping-how-to-get-aggregates-example_1_obtaining_group_aggregates-cs
        private void Button1_Click(object sender, RoutedEventArgs e)
        {
            foreach (QueryableCollectionViewGroup item in this.radGridView.Items.Groups)
            {
                if (item.Key.Equals("24"))
                {
                    MessageBox.Show(item.AggregateResults[0].FormattedValue.ToString());
                }
            }
        }
        // << radgridview-grouping-how-to-get-aggregates-example_1_obtaining_group_aggregates-cs
    }
}