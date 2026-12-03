using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class GroupingGroupFooters : Window
    {
        public GroupingGroupFooters()
        {
            this.InitializeComponent();
        }

        // >> radgridview-grouping-group-footers-block_3-cs
        private void EnableGroupFooters()
        {
            this.radGridView.ShowGroupFooters = true;
        }
        // << radgridview-grouping-group-footers-block_3-cs
    }
}