using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.GanttView
{
    public partial class EventsOverview : Window
    {
        public EventsOverview()
        {
            this.InitializeComponent();
        }

        // >> radganttview-events-overview-example_1_canceling_the_editing_of_a_task-cs
        private void GanttView_TaskEditing(object sender, Telerik.Windows.Controls.GanttView.TaskEditingEventArgs e)
        {
            //  if (your condition here)
            //{
            //	e.Cancel = true;
            //}
        }
        // << radganttview-events-overview-example_1_canceling_the_editing_of_a_task-cs

        // >> radganttview-events-overview-example_2_show_task_duration_after_it_has_been_edited-cs
        private void GanttView_TaskEdited(object sender, Telerik.Windows.Controls.GanttView.TaskEditedEventArgs e)
        {
            var durationAfterEditing = e.Task.Duration;
            MessageBox.Show($"The duration after editing is - {durationAfterEditing}");
        }
        // << radganttview-events-overview-example_2_show_task_duration_after_it_has_been_edited-cs
    }
}