using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class GroupingBasics : Window
    {
        public GroupingBasics()
        {
            this.InitializeComponent();
            // >> radgridview-grouping-basics-disable_grouping_for_a_specific_column-cs
            this.radGridView.Columns["Title"].IsGroupable = false;
            // << radgridview-grouping-basics-disable_grouping_for_a_specific_column-cs
        }
    }
}