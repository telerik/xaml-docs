Imports System.Windows

Namespace WpfApplication.SamplesCS.GanttView
    Public Partial Class EventsOverview
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radganttview-events-overview-example_1_canceling_the_editing_of_a_task-vb
        Private Sub GanttView_TaskEditing(sender As Object, e As Telerik.Windows.Controls.GanttView.TaskEditingEventArgs)
            '  if (your condition here)
            '{
            '	e.Cancel = true;
            '}
        End Sub
        ' << radganttview-events-overview-example_1_canceling_the_editing_of_a_task-vb

        ' >> radganttview-events-overview-example_2_show_task_duration_after_it_has_been_edited-vb
        Private Sub GanttView_TaskEdited(sender As Object, e As Telerik.Windows.Controls.GanttView.TaskEditedEventArgs)
            Dim durationAfterEditing = e.Task.Duration
            MessageBox.Show($"The duration after editing is - {durationAfterEditing}")
        End Sub
        ' << radganttview-events-overview-example_2_show_task_duration_after_it_has_been_edited-vb
    End Class
End Namespace
