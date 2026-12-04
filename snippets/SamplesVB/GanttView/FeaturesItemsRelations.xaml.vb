Imports System.Windows
Imports Telerik.Windows.Controls.GanttView

Namespace WpfApplication.SamplesCS.GanttView
    Public Partial Class FeaturesItemsRelations
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub CreateTaskRelations()
            Dim [date] = Date.Now
            ' >> radganttview-features-items-relations-block_1-vb
            Dim task1 = New GanttTask([date], [date].AddDays(1), "task 1")
            Dim task2 = New GanttTask([date].AddDays(1), [date].AddDays(1).AddHours(15), "task 2")

            task2.Dependencies.Add(New Dependency() With {
                .FromTask = task1
            })
            ' << radganttview-features-items-relations-block_1-vb
        End Sub
    End Class
End Namespace
