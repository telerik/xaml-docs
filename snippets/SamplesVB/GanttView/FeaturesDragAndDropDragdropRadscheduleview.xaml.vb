Imports Telerik.Windows.Controls
Imports System.Windows
Imports System
Imports System.Collections.Generic
Imports System.Collections.ObjectModel
Imports System.Linq
Imports Telerik.Windows.Controls.GanttView
Imports Telerik.Windows.Controls.Scheduling
Imports Telerik.Windows.Controls.ScheduleView
Imports Telerik.Windows.DragDrop.Behaviors

Namespace WpfApplication.SamplesCS.GanttView
    Public Partial Class FeaturesDragAndDropDragdropRadscheduleview
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Class Scope2
            ' >> radganttview-features-drag-and-drop-dragdrop-radscheduleview-block_2-vb
            Public Class ViewModel
                Inherits ViewModelBase
                Private appointmentsField As ObservableCollection(Of Appointment)

                Public Sub New()
                    appointmentsField = GetAppointments()
                End Sub

                Public Property Appointments As ObservableCollection(Of Appointment)
                    Get
                        Return appointmentsField
                    End Get

                    Set(value As ObservableCollection(Of Appointment))
                        appointmentsField = value
                        OnPropertyChanged(Function() Appointments)
                    End Set
                End Property

                Private Function GetAppointments() As ObservableCollection(Of Appointment)
                    Dim appointments = New ObservableCollection(Of Appointment)()
                    appointments.Add(New Appointment With {
    .Subject = "Alexander Tuckings",
    .Body = "Software Developer - C#, VB.NET / JavaScript",
    .Start = Date.Today,
    .[End] = Date.Today.AddHours(1)
})
                    appointments.Add(New Appointment With {
    .Subject = "Pett Grishith",
    .Body = "ASP.NET Support Officer - Microsot SQL Server 2005 /2008",
    .Start = Date.Today.AddDays(1),
    .[End] = Date.Today.AddDays(1).AddHours(2)
})
                    appointments.Add(New Appointment With {
    .Subject = "Earick Danstin",
    .Body = "Software Developer - experience with C# and ASP.NET, experience with MS SQL Server",
    .Start = Date.Today.AddDays(2),
    .[End] = Date.Today.AddDays(2).AddHours(3)
})

                    Return appointments
                End Function
            End Class
            ' << radganttview-features-drag-and-drop-dragdrop-radscheduleview-block_2-vb
        End Class

        Private Class Scope4
            ' >> radganttview-features-drag-and-drop-dragdrop-radscheduleview-block_4-vb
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
                    Dim start = Enumerable.Min(Of GanttTask, Global.System.DateTime)(tasks, CType(Function(t) CDate(t.Start), Func(Of GanttTask, Date))).Date
                    Dim [end] = Enumerable.Max(Of GanttTask, Global.System.DateTime)(tasks, CType(Function(t) CDate(t.End), Func(Of GanttTask, Date))).Date
                    visibleRangeField = New DateRange(start.AddHours(-12), [end].AddDays(3))
                End Sub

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
            ' << radganttview-features-drag-and-drop-dragdrop-radscheduleview-block_4-vb
        End Class
    End Class

    ' >> radganttview-features-drag-and-drop-dragdrop-radscheduleview-block_5-vb
    Public Class CustomGanttDragDropBehavior
        Inherits GanttDragDropBehavior
        Protected Overrides Function CanStartDrag(state As SchedulingDragDropState) As Boolean
            Return state.IsReorderOperation
        End Function
    End Class
    ' << radganttview-features-drag-and-drop-dragdrop-radscheduleview-block_5-vb

    ' >> radganttview-features-drag-and-drop-dragdrop-radscheduleview-block_6-vb
    Public Class CustomScheduleViewDragDropBehavior
        Inherits ScheduleViewDragDropBehavior
        Public Overrides Function ConvertDraggedData(data As Object) As IEnumerable(Of IOccurrence)
            Dim payload = TryCast(DataObjectHelper.GetData(data, GetType(SchedulingDragOperationPayload), True), SchedulingDragOperationPayload)
            If payload IsNot Nothing Then
                Return payload.DraggedItems.OfType(Of IGanttTask)().[Select](Function(p) New Appointment With {
                    .Subject = p.Title,
                    .Start = p.Start,
                    .[End] = p.End
                }).Cast(Of IOccurrence)().ToList()
            End If

            Return MyBase.ConvertDraggedData(data)
        End Function

        Public Overrides Function CanStartDrag(state As Telerik.Windows.Controls.DragDropState) As Boolean
            Return state.DraggedAppointments.Count() < 2
        End Function
    End Class
    ' << radganttview-features-drag-and-drop-dragdrop-radscheduleview-block_6-vb

    ' >> radganttview-features-drag-and-drop-dragdrop-radscheduleview-block_7-vb
    Public Class CustomScheduleViewConverter
        Implements IDataObjectProvider
        Public Function GetData(type As String, autoConvert As Boolean, draggedAppointments As IEnumerable(Of IOccurrence)) As Object Implements IDataObjectProvider.GetData
            If Equals(type, GetType(IDateRange).FullName) Then
                Return draggedAppointments.[Select](New Func(Of IOccurrence, IDateRange)(AddressOf CreateGanttTaskForOccurence))
            End If

            Return Nothing
        End Function

        Public Function GetFormats() As String() Implements IDataObjectProvider.GetFormats
            Return {GetType(ScheduleViewDragDropPayload).FullName}
        End Function

        Private Function CreateGanttTaskForOccurence(arg As IOccurrence) As IDateRange
            Dim app = TryCast(arg, IAppointment)
            If app IsNot Nothing Then
                Return New GanttTask With {
                    .Title = app.Subject,
                    .Start = app.Start,
                    .[End] = app.End
                }
            End If

            Return Nothing
        End Function
    End Class
    ' << radganttview-features-drag-and-drop-dragdrop-radscheduleview-block_7-vb
End Namespace
