using Telerik.Windows.Controls;
using System.Windows;
using System;
using System.Collections.ObjectModel;
using Telerik.Windows.Controls.GanttView;

namespace WpfApplication.SamplesCS.GanttView
{
    public partial class FeaturesItemsAddremove : Window
    {
        private ObservableCollection<GanttTask> Tasks = new ObservableCollection<GanttTask>();

        public FeaturesItemsAddremove()
        {
            this.InitializeComponent();
        }

        private void AddRemoveTasks()
        {
            // >> radganttview-features-items-addremove-block_1-cs
            var summaryTask = new GanttTask()
            {
                Start = new DateTime(2012, 2, 13),
                End = new DateTime(2012, 2, 20),
                Title = "Iteration 3",
                Progress = 45
            };

            Tasks.Add(summaryTask);
            // << radganttview-features-items-addremove-block_1-cs

            // >> radganttview-features-items-addremove-block_2-cs
            var task1 = new GanttTask()
            {
                Start = new DateTime(2012, 2, 13),
                End = new DateTime(2012, 2, 16),
                Title = "testing"
            };

            var task2 = new GanttTask()
            {
                Start = new DateTime(2012, 2, 16),
                End = new DateTime(2012, 2, 20),
                Title = "fixing"
            };
            summaryTask.Children.Add(task1);
            summaryTask.Children.Add(task2);
            // << radganttview-features-items-addremove-block_2-cs

            // >> radganttview-features-items-addremove-block_3-cs
            summaryTask.Children.Remove(task1);
            summaryTask.Children.RemoveAt(0);

            Tasks.Remove(summaryTask);
            // << radganttview-features-items-addremove-block_3-cs
        }
    }
}