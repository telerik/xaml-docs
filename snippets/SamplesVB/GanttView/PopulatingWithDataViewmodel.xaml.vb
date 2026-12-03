Imports System.Windows
Imports System.Collections.ObjectModel
Imports Telerik.Windows.Controls.GanttView
Imports Telerik.Windows.Core

Namespace WpfApplication.SamplesCS.GanttView
    Public Partial Class PopulatingWithDataViewmodel
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Class Scope2
            ' >> radganttview-populating-with-data-viewmodel-block_2-vb
            Public Class MyViewModel
            End Class
            ' << radganttview-populating-with-data-viewmodel-block_2-vb
        End Class

        ' >> radganttview-populating-with-data-viewmodel-block_3-vb
        Public Class MyViewModel
            Inherits PropertyChangedBase
            Private tasksField As ObservableCollection(Of GanttTask)

            Public Property Tasks As ObservableCollection(Of GanttTask)
                Get
                    Return tasksField
                End Get
                Set(value As ObservableCollection(Of GanttTask))
                    tasksField = value
                    OnPropertyChanged(Function() Tasks)
                End Set
            End Property
        End Class
        ' << radganttview-populating-with-data-viewmodel-block_3-vb

        Private Class Scope4
            Public Class MyViewModel
                Private tasks As ObservableCollection(Of GanttTask)

                ' >> radganttview-populating-with-data-viewmodel-block_4-vb
                Public Sub New()
                    Dim [date] = Date.Now

                    Dim ganttAPI = New GanttTask() With {
                        .Start = [date],
                        .[End] = [date].AddDays(2),
                        .Title = "Design public API"
                    }
                    Dim ganttRendering = New GanttTask() With {
                        .Start = [date].AddDays(2).AddHours(8),
                        .[End] = [date].AddDays(4),
                        .Title = "Gantt Rendering"
                    }
                    Dim ganttDemos = New GanttTask() With {
                        .Start = [date].AddDays(5),
                        .[End] = [date].AddDays(7),
                        .Title = "Gantt Demos"
                    }

                    Dim milestone = New GanttTask() With {
                        .Start = [date].AddDays(7),
                        .[End] = [date].AddDays(7).AddHours(1),
                        .Title = "Review",
                        .IsMilestone = True
                    }

                    ganttRendering.Dependencies.Add(New Dependency() With {
                        .FromTask = ganttAPI
                    })
                    ganttDemos.Dependencies.Add(New Dependency() With {
                        .FromTask = ganttRendering
                    })
                    Dim iterationTask = New GanttTask([date], [date].AddDays(7), "Iteration 1")
                    iterationTask.Children.Add(ganttAPI)
                    iterationTask.Children.Add(ganttRendering)
                    iterationTask.Children.Add(ganttDemos)
                    iterationTask.Children.Add(milestone)


                    tasks = New ObservableCollection(Of GanttTask)() From {
                        iterationTask
                    }
                End Sub
                ' << radganttview-populating-with-data-viewmodel-block_4-vb
            End Class
        End Class

        Private Sub SetDataContext()
            ' >> radganttview-populating-with-data-viewmodel-block_6-vb
            DataContext = New MyViewModel()
            ' << radganttview-populating-with-data-viewmodel-block_6-vb
        End Sub
    End Class
End Namespace
