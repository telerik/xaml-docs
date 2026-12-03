Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Collections
Imports System.Collections.ObjectModel
Imports Telerik.Windows.Controls.GanttView
Imports Telerik.Windows.Controls.Scheduling

Namespace WpfApplication.SamplesCS.GanttView
    Public Partial Class FeaturesItemsCustomGantttask
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Class Scope1
            ' >> radganttview-features-items-custom-gantttask-block_1-vb
            Public Class MyGanttTask
                Inherits GanttTask
            End Class
            ' << radganttview-features-items-custom-gantttask-block_1-vb
        End Class

        ' >> radganttview-features-items-custom-gantttask-block_2-vb
        Public Class MyGanttTask
            Inherits GanttTask
            Public Property CustomDescription As String
        End Class
        ' << radganttview-features-items-custom-gantttask-block_2-vb

        ' >> radganttview-features-items-custom-gantttask-block_3-vb
        Public Class ViewModel
            Inherits ViewModelBase
            Private tasksField As ObservableCollection(Of MyGanttTask)

            Private visibleTimeField As DateRange

            Public Sub New()
                Dim [date] = Date.Now
                Dim ganttAPI = New MyGanttTask() With {
    .Start = [date],
    .[End] = [date].AddDays(2),
    .Title = "Design public API",
    .Description = "Description: Design public API",
    .CustomDescription = "Custom Description: Design public API"
}
                Dim ganttRendering = New MyGanttTask() With {
    .Start = [date].AddDays(2).AddHours(8),
    .[End] = [date].AddDays(4),
    .Title = "Gantt Rendering",
    .Description = "Description: Gantt Rendering",
    .CustomDescription = "Custom Description: Gantt Rendering"
}
                Dim ganttDemos = New MyGanttTask() With {
    .Start = [date].AddDays(4.5),
    .[End] = [date].AddDays(7),
    .Title = "Gantt Demos",
    .Description = "Description: Gantt Demos",
    .CustomDescription = "Custom Description: Gantt Demos"
}
                Dim milestone = New MyGanttTask() With {
    .Start = [date].AddDays(7),
    .[End] = [date].AddDays(7).AddHours(1),
    .Title = "Review",
    .Description = "Description: Review",
    .IsMilestone = True,
    .CustomDescription = "Custom Description: Review"
}

                ganttRendering.Dependencies.Add(New Dependency() With {
                    .FromTask = ganttAPI
                })
                ganttDemos.Dependencies.Add(New Dependency() With {
                    .FromTask = ganttRendering
                })

                Dim iterationTask = New MyGanttTask() With {
    .Start = [date],
    .[End] = [date].AddDays(7),
    .Title = "Iteration 1",
    .CustomDescription = "Custom Description: Iteration 1"
}

                tasksField = New ObservableCollection(Of MyGanttTask)() From {
                    iterationTask
                }
                visibleTimeField = New DateRange([date].AddDays(-1), [date].AddDays(9))
            End Sub

            Public Property Tasks As ObservableCollection(Of MyGanttTask)
                Get
                    Return tasksField
                End Get
                Set(value As ObservableCollection(Of MyGanttTask))
                    tasksField = value
                    OnPropertyChanged(Function() Tasks)
                End Set
            End Property

            Public Property VisibleTime As DateRange
                Get
                    Return visibleTimeField
                End Get
                Set(value As DateRange)
                    If visibleTimeField IsNot value Then
                        visibleTimeField = value
                        OnPropertyChanged(Function() VisibleTime)
                    End If
                End Set
            End Property
        End Class
        ' << radganttview-features-items-custom-gantttask-block_3-vb

        Public Class DependantExample
            Implements IDependant
            Private DependenciesField As ObservableCollection(Of IDependency) = New ObservableCollection(Of IDependency)()

            ' >> radganttview-features-items-custom-gantttask-block_5-vb
            Private ReadOnly Property Dependencies As IEnumerable Implements IDependant.Dependencies
                Get
                    Return DependenciesField
                End Get
            End Property

            Public Function AddDependency(fromTask As IGanttTask, type As DependencyType) As IDependency Implements IDependant.AddDependency
                If fromTask IsNot Nothing Then
                    Dim dependency = New Dependency With {
                        .FromTask = fromTask,
                        .Type = type
                    }

                    DependenciesField.Add(dependency)
                    Return dependency
                End If

                Return Nothing
            End Function

            Public Function RemoveDependency(dependency As IDependency) As Boolean Implements IDependant.RemoveDependency
                Return False
            End Function
            ' << radganttview-features-items-custom-gantttask-block_5-vb
        End Class
    End Class
End Namespace
