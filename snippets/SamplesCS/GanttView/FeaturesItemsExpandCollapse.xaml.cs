using Telerik.Windows.Controls;
using System.Windows;
using System.Collections.Generic;
using Telerik.Windows.Core;
using Telerik.Windows.Controls.GanttView;
using Telerik.Windows.Controls.Scheduling;

namespace WpfApplication.SamplesCS.GanttView
{
    public partial class FeaturesItemsExpandCollapse : Window
    {
        private RadGanttView GanttView;
        private RadGanttView ganttView;
        private IList<GanttTask> myTasksSource;

        public FeaturesItemsExpandCollapse()
        {
            this.InitializeComponent();
        }

        private class Scope1
        {
            // >> radganttview-features-items-expand-collapse-block_1-cs
            public class CustomInitialExpandBehavior : IInitialExpandBehavior
            {
                //...
                // << radganttview-features-items-expand-collapse-block_1-cs
                public bool ShouldExpandItemByDefault(Telerik.Windows.Core.HierarchicalItem item)
                {
                    return false;
                }
            }
        }

        // >> radganttview-features-items-expand-collapse-block_2-cs
        public class CustomInitialExpandBehavior : IInitialExpandBehavior
        {
            public bool ShouldExpandItemByDefault(Telerik.Windows.Core.HierarchicalItem item)
            {
                var shouldExpand = item.Level > 0;

                return shouldExpand;
            }
        }
        // << radganttview-features-items-expand-collapse-block_2-cs

        // >> radganttview-features-items-expand-collapse-block_6-cs
        private void ExpandButton_Click(object sender, RoutedEventArgs e)
        {
            var firstTask = (this.GanttView.TasksSource as IList<GanttTask>)[0];
            this.GanttView.ExpandCollapseService.ExpandItem(firstTask);
        }

        private void CollapseButton_Click(object sender, RoutedEventArgs e)
        {
            var firstTask = (this.GanttView.TasksSource as IList<GanttTask>)[0];
            this.GanttView.ExpandCollapseService.CollapseItem(firstTask);
        }
        // << radganttview-features-items-expand-collapse-block_6-cs

        private void GetExpandedState()
        {
            // >> radganttview-features-items-expand-collapse-getting_the_expanded_state_of_gantttask_via_the_corresponding_hierarchicalitem-cs
            GanttTask task = myTasksSource[0];
            HierarchicalItem hierarchicalItem = this.ganttView.ExpandCollapseService.HierarchicalCollectionAdapter.GetItemWrapperByItemKey(task);
            bool isTaskExpanded = hierarchicalItem.IsExpanded;
            // << radganttview-features-items-expand-collapse-getting_the_expanded_state_of_gantttask_via_the_corresponding_hierarchicalitem-cs
        }
    }
}