Imports System.Windows
Imports System
Imports Telerik.Windows.Controls.GanttView

Namespace WpfApplication.SamplesCS.GanttView
    Public Partial Class FeaturesItemsGantttaskDeadline
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub CreateTaskWithDeadline()
            ' >> radganttview-features-items-gantttask-deadline-block_1-vb
            Dim task = New GanttTask() With {
    .Start = New DateTime(2014, 6, 6),
    .[End] = New DateTime(2014, 6, 8),
    .Deadline = New DateTime(2014, 6, 9),
    .Title = "Gantt Rendering"
}
            ' << radganttview-features-items-gantttask-deadline-block_1-vb
        End Sub

        ' >> radganttview-features-items-gantttask-deadline-block_2-vb
        Public Class CustomGanttTask
            Inherits GanttTask
            Protected Overrides Function CheckIsExpired() As Boolean
                Return Deadline < Start
            End Function
        End Class
        ' << radganttview-features-items-gantttask-deadline-block_2-vb
    End Class
End Namespace
