using Telerik.Windows.Controls;
using System.Windows;
using System;
using Telerik.Windows.Controls.GanttView;

namespace WpfApplication.SamplesCS.GanttView
{
    public partial class FeaturesItemsGantttaskDeadline : Window
    {
        public FeaturesItemsGantttaskDeadline()
        {
            this.InitializeComponent();
        }

        private void CreateTaskWithDeadline()
        {
            // >> radganttview-features-items-gantttask-deadline-block_1-cs
            var task = new GanttTask()
            {
                Start = new DateTime(2014, 6, 6),
                End = new DateTime(2014, 6, 8),
                Deadline = new DateTime(2014, 6, 9),
                Title = "Gantt Rendering"
            };
            // << radganttview-features-items-gantttask-deadline-block_1-cs
        }

        // >> radganttview-features-items-gantttask-deadline-block_2-cs
        public class CustomGanttTask : GanttTask
        {
            protected override bool CheckIsExpired()
            {
                return this.Deadline < this.Start;
            }
        }
        // << radganttview-features-items-gantttask-deadline-block_2-cs
    }
}