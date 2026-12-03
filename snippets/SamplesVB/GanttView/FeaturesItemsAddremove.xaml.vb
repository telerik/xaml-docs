Imports System.Windows
Imports System
Imports System.Collections.ObjectModel
Imports Telerik.Windows.Controls.GanttView

Namespace WpfApplication.SamplesCS.GanttView
    Public Partial Class FeaturesItemsAddremove
        Inherits Window
        Private Tasks As ObservableCollection(Of GanttTask) = New ObservableCollection(Of GanttTask)()

        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub AddRemoveTasks()
            ' >> radganttview-features-items-addremove-block_1-vb
            Dim summaryTask = New GanttTask() With {
    .Start = New DateTime(2012, 2, 13),
    .[End] = New DateTime(2012, 2, 20),
    .Title = "Iteration 3",
    .Progress = 45
}

            Tasks.Add(summaryTask)
            ' << radganttview-features-items-addremove-block_1-vb

            ' >> radganttview-features-items-addremove-block_2-vb
            Dim task1 = New GanttTask() With {
    .Start = New DateTime(2012, 2, 13),
    .[End] = New DateTime(2012, 2, 16),
    .Title = "testing"
}

            Dim task2 = New GanttTask() With {
    .Start = New DateTime(2012, 2, 16),
    .[End] = New DateTime(2012, 2, 20),
    .Title = "fixing"
}
            summaryTask.Children.Add(task1)
            summaryTask.Children.Add(task2)
            ' << radganttview-features-items-addremove-block_2-vb

            ' >> radganttview-features-items-addremove-block_3-vb
            summaryTask.Children.Remove(task1)
            summaryTask.Children.RemoveAt(0)

            Tasks.Remove(summaryTask)
            ' << radganttview-features-items-addremove-block_3-vb
        End Sub
    End Class
End Namespace
