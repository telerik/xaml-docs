Imports Telerik.Windows.Controls
Imports System.Windows
Imports System
Imports System.Collections.Generic
Imports System.Collections.ObjectModel
Imports System.Linq
Imports Telerik.Windows.Controls.GanttView
Imports Telerik.Windows.Controls.Scheduling
Imports Telerik.Windows.DragDrop.Behaviors

Namespace WpfApplication.SamplesCS.GanttView
    Public Class Project
        Public Property Name As String

        Public Property Start As Date

        Public Property [End] As Date
    End Class

    Public Partial Class FeaturesDragAndDropDragdropRadlistbox
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Class Scope2
            ' >> radganttview-features-drag-and-drop-dragdrop-radlistbox-block_2-vb
            Public Class ViewModel
                Inherits ViewModelBase
                Private projectsField As ObservableCollection(Of Project)

                Public Sub New()
                    projectsField = GetProjects()
                End Sub

                Public Property Projects As ObservableCollection(Of Project)
                    Get
                        Return projectsField
                    End Get

                    Set(value As ObservableCollection(Of Project))
                        projectsField = value
                        OnPropertyChanged(Function() Projects)
                    End Set
                End Property

                Private Function GetProjects() As ObservableCollection(Of Project)
                    Dim projects = New ObservableCollection(Of Project)()
                    projects.Add(New Project With {
                        .Name = "Project 1",
                        .Start = Date.Today,
                        .[End] = Date.Today.AddDays(2)
                    })
                    projects.Add(New Project With {
                        .Name = "Project 2",
                        .Start = Date.Today.AddDays(2),
                        .[End] = Date.Today.AddDays(4)
                    })
                    Return projects
                End Function
            End Class
            ' << radganttview-features-drag-and-drop-dragdrop-radlistbox-block_2-vb
        End Class

        Private Class Scope4
            ' >> radganttview-features-drag-and-drop-dragdrop-radlistbox-block_4-vb
            Public Class ViewModel
                Inherits ViewModelBase
                '...
                Private tasks As ObservableCollection(Of GanttTask)

                Private visibleRangeField As DateRange

                Public Sub New()
                    '...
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
                    Dim start = tasks.Min(Function(t) t.Start).[Date]
                    Dim [end] = tasks.Max(Function(t) t.[End]).[Date]
                    visibleRangeField = New DateRange(start.AddHours(-12), [end].AddDays(3))
                End Sub

                '...

                Public Property GanttTasks As ObservableCollection(Of GanttTask)
                    Get
                        Return tasks
                    End Get

                    Set(value As ObservableCollection(Of GanttTask))
                        tasks = value
                        OnPropertyChanged(Function() GanttTasks)
                    End Set
                End Property

                Public Property VisibleRange As DateRange
                    Get
                        Return visibleRangeField
                    End Get

                    Set(value As DateRange)
                        visibleRangeField = value
                        OnPropertyChanged(Function() VisibleRange)
                    End Set
                End Property

                '...
            End Class
            ' << radganttview-features-drag-and-drop-dragdrop-radlistbox-block_4-vb
        End Class
    End Class

    Namespace FeaturesDragAndDropDragdropRadlistboxNS
        ' >> radganttview-features-drag-and-drop-dragdrop-radlistbox-block_5-vb
        Public Class CustomGanttDragDropBehavior
            Inherits GanttDragDropBehavior
            Protected Overrides Function CanStartDrag(state As SchedulingDragDropState) As Boolean
                Return state.IsReorderOperation
            End Function
        End Class
        ' << radganttview-features-drag-and-drop-dragdrop-radlistbox-block_5-vb

        ' >> radganttview-features-drag-and-drop-dragdrop-radlistbox-block_6-vb
        Public Class CustomGanttConverter
            Inherits DataConverter
            Public Overrides Function ConvertTo(data As Object, format As String) As Object
                If Equals(format, GetType(Project).FullName) Then
                    Dim project = TryCast(DataObjectHelper.GetData(data, GetType(SchedulingDragOperationPayload), True), SchedulingDragOperationPayload)
                    If project IsNot Nothing Then
                        Return project.DraggedItems.OfType(Of IGanttTask)().[Select](Function(p) New Project With {
                            .Name = p.Title,
                            .Start = p.Start,
                            .[End] = p.[End]
                        })
                    End If
                End If

                Return Nothing
            End Function

            Public Overrides Function GetConvertToFormats() As String()
                Return {GetType(Project).FullName}
            End Function
        End Class
        ' << radganttview-features-drag-and-drop-dragdrop-radlistbox-block_6-vb

        ' >> radganttview-features-drag-and-drop-dragdrop-radlistbox-block_7-vb
        Public Class CustomListBoxConverter
            Inherits DataConverter
            Public Overrides Function ConvertTo(data As Object, format As String) As Object
                Dim draggedProjectItem = TryCast(TryCast(DataObjectHelper.GetData(data, GetType(Project), True), List(Of Object)).First(), Project)
                Dim task = New GanttTask With {
                    .Title = draggedProjectItem.Name,
                    .Start = draggedProjectItem.Start,
                    .[End] = draggedProjectItem.[End]
                }

                Return task
            End Function

            Public Overrides Function GetConvertToFormats() As String()
                Return New String() {GetType(IDateRange).FullName}
            End Function
        End Class
        ' << radganttview-features-drag-and-drop-dragdrop-radlistbox-block_7-vb
    End Namespace
End Namespace
