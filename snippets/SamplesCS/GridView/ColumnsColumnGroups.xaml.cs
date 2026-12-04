using Telerik.Windows.Controls;
using System.Windows;
using System.Collections.Generic;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class ColumnsColumnGroups : Window
    {
        private RadGridView GridView;

        public ColumnsColumnGroups()
        {
            this.InitializeComponent();

            var groupsToAdd = new List<GridViewColumnGroup>();
            var groupsToRemove = new List<GridViewColumnGroup>();

            // >> radgridview-columns-column-groups-example_4_add_or_remove_multiple_column_groups_at_once-cs
            this.GridView.ColumnGroups.AddRange(groupsToAdd);

            this.GridView.ColumnGroups.RemoveRange(groupsToRemove);
            // << radgridview-columns-column-groups-example_4_add_or_remove_multiple_column_groups_at_once-cs

            // >> radgridview-columns-column-groups-example_5_suspend_and_resume_notifications-cs
            this.GridView.ColumnGroups.SuspendNotifications();
            foreach (var group in groupsToAdd)
            {
                this.GridView.ColumnGroups.Add(group);
            }

            foreach (var group in groupsToRemove)
            {

                this.GridView.ColumnGroups.Remove(group);
            }

            this.GridView.ColumnGroups.ResumeNotifications();
            // << radgridview-columns-column-groups-example_5_suspend_and_resume_notifications-cs
        }
    }
}