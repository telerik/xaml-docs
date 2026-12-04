Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Collections.Generic
Imports System.Collections.ObjectModel
Imports System.Windows.Controls
Imports Telerik.Windows.Controls.GanttView
Imports Telerik.Windows.Controls.Scheduling
Imports Telerik.Windows.Core
Imports Telerik.Windows.Rendering
Imports Telerik.Windows.Rendering.Virtualization

Namespace WpfApplication.SamplesCS.GanttView
    Public Partial Class HowtoCustomizeTheTimeline
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radganttview-howto-customize-the-timeline-block_1-vb
        Public Class GanttDeadlineTask
            Inherits GanttTask
            Private ganttDeadLineField As Date?

            Public Property GanttDeadLine As Date?
                Get
                    Return ganttDeadLineField
                End Get
                Set(value As Date?)
                    If ganttDeadLineField <> value Then
                        ganttDeadLineField = value
                        OnPropertyChanged(Function() GanttDeadLine)
                    End If
                End Set
            End Property
        End Class
        ' << radganttview-howto-customize-the-timeline-block_1-vb

        Private Class Scope2
            ' >> radganttview-howto-customize-the-timeline-block_2-vb
            Public Class MyViewModel
                Inherits ViewModelBase
                Private _Tasks As ObservableCollection(Of GanttTask)
                Private _VisibleTime As DateRange

                Public Sub New()
                    Dim [date] = Date.Now
                    Dim ganttAPI = New GanttDeadlineTask() With {
    .Start = [date],
    .[End] = [date].AddDays(2),
    .Title = "Design public API",
    .Description = "Description: Design public API",
    .GanttDeadLine = [date].AddDays(1)
}
                    Dim ganttRendering = New GanttDeadlineTask() With {
    .Start = [date].AddDays(2).AddHours(8),
    .[End] = [date].AddDays(4),
    .Title = "Gantt Rendering",
    .Description = "Description: Gantt Rendering",
    .GanttDeadLine = [date].AddDays(5)
}
                    Dim ganttDemos = New GanttDeadlineTask() With {
    .Start = [date].AddDays(4.5),
    .[End] = [date].AddDays(7),
    .Title = "Gantt Demos",
    .Description = "Description: Gantt Demos",
    .GanttDeadLine = [date].AddDays(7)
}
                    Dim milestone = New GanttDeadlineTask() With {
    .Start = [date].AddDays(7),
    .[End] = [date].AddDays(7).AddHours(1),
    .Title = "Review",
    .Description = "Review",
    .GanttDeadLine = [date].AddDays(8),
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
                    _Tasks = New ObservableCollection(Of GanttTask)() From {
                        iterationTask
                    }
                    _VisibleTime = New DateRange([date].AddDays(-1), [date].AddDays(9))
                End Sub

                Public Property Tasks As ObservableCollection(Of GanttTask)
                    Get
                        Return _Tasks
                    End Get
                    Set(value As ObservableCollection(Of GanttTask))
                        If _Tasks IsNot value Then
                            _Tasks = value
                            OnPropertyChanged(Function() Tasks)
                        End If
                    End Set
                End Property

                Public Property VisibleTime As DateRange
                    Get
                        Return _VisibleTime
                    End Get
                    Set(value As DateRange)
                        If _VisibleTime IsNot value Then
                            _VisibleTime = value
                            OnPropertyChanged(Function() VisibleTime)
                        End If
                    End Set
                End Property
            End Class
            ' << radganttview-howto-customize-the-timeline-block_2-vb
        End Class

        Private Class ScopeA
            ' >> radganttview-howto-customize-the-timeline-block_3-vb
            Public Class TimeLineDeadlineEventInfo
                Inherits SlotInfo
                Public Sub New(timeRange As Range(Of Long), index As Integer)
                    MyBase.New(timeRange, index, index)
                End Sub

                Public Overrides Function Equals(obj As Object) As Boolean
                    Return Equals(TryCast(obj, TimeLineDeadlineEventInfo))
                End Function

                Public Overrides Function GetHashCode() As Integer
                    Return MyBase.GetHashCode()
                End Function
            End Class
            ' << radganttview-howto-customize-the-timeline-block_3-vb

            ' >> radganttview-howto-customize-the-timeline-block_4-vb
            Public Class TimeLineDeadlineBehavior
                Inherits DefaultGanttTimeLineVisualizationBehavior
                Protected Overrides Iterator Function GetEventInfos(state As TimeLineVisualizationState, hierarchicalItem As HierarchicalItem) As IEnumerable(Of IEventInfo)
                    For Each eventInfo In MyBase.GetEventInfos(state, hierarchicalItem)
                        Yield eventInfo
                    Next

                    Dim task = TryCast(hierarchicalItem.SourceItem, GanttDeadlineTask)
                    Dim deadline = If(task IsNot Nothing, task.GanttDeadLine, Nothing)

                    If deadline.HasValue Then
                        Dim roundedDeadline = state.Rounder.Round(New DateRange(deadline.Value, deadline.Value))
                        Dim deadlineRange = New Range(Of Long)(roundedDeadline.Start.Ticks, roundedDeadline.End.Ticks)

                        If deadlineRange.IntersectsWith(state.VisibleTimeRange) Then
                            Yield New TimeLineDeadlineEventInfo(deadlineRange, hierarchicalItem.Index)
                        End If
                    End If
                End Function
            End Class
            ' << radganttview-howto-customize-the-timeline-block_4-vb
        End Class

        Private Class Scope5
            ' >> radganttview-howto-customize-the-timeline-block_5-vb
            Public Class MyViewModel
                Inherits ViewModelBase
                '...
                Private _TimeLineDeadlineBehavior As ITimeLineVisualizationBehavior

                Public Sub New()
                    '...
                    _TimeLineDeadlineBehavior = New TimeLineDeadlineBehavior()
                End Sub

                '...

                Public Property TimeLineDeadlineBehavior As ITimeLineVisualizationBehavior
                    Get
                        Return _TimeLineDeadlineBehavior
                    End Get
                    Set(value As ITimeLineVisualizationBehavior)
                        If _TimeLineDeadlineBehavior IsNot value Then
                            _TimeLineDeadlineBehavior = value
                            OnPropertyChanged(Function() TimeLineDeadlineBehavior)
                        End If
                    End Set
                End Property
            End Class
            ' << radganttview-howto-customize-the-timeline-block_5-vb
        End Class
    End Class

    ' >> radganttview-howto-customize-the-timeline-block_6-vb
    Public Class TimeLineDeadlineContainer
        Inherits Control
        Implements IDataContainer
        Public Sub New()
            DefaultStyleKey = GetType(TimeLineDeadlineContainer)
        End Sub

        Public Property DataItem As Object Implements IDataContainer.DataItem
    End Class
    ' << radganttview-howto-customize-the-timeline-block_6-vb

    ' >> radganttview-howto-customize-the-timeline-block_8-vb
    Public Class TimeLineDeadlineContainerSelector
        Inherits DefaultTimeLineContainerSelector
        Private Shared ReadOnly timelineDeadlineEventInfoContainerType As ContainerTypeIdentifier = ContainerTypeIdentifier.FromType(Of TimeLineDeadlineContainer)()

        Public Overrides Function GetContainerType(item As Object) As ContainerTypeIdentifier
            If TypeOf item Is TimeLineDeadlineEventInfo Then
                Return timelineDeadlineEventInfoContainerType
            End If

            Return MyBase.GetContainerType(item)
        End Function
    End Class
    ' << radganttview-howto-customize-the-timeline-block_8-vb

    ' >> radganttview-howto-customize-the-timeline-block_10-vb
    Public Class TimeLineDeadlineEventInfo
        Inherits TimeSlotInfo
        Public Sub New(timeRange As Range(Of Long))
            MyBase.New(timeRange)
        End Sub

        Public Overrides Function Equals(obj As Object) As Boolean
            Return Equals(TryCast(obj, TimeLineDeadlineEventInfo))
        End Function

        Public Overrides Function GetHashCode() As Integer
            Return MyBase.GetHashCode()
        End Function
    End Class
    ' << radganttview-howto-customize-the-timeline-block_10-vb

    ' >> radganttview-howto-customize-the-timeline-block_11-vb
    Public Class TimeLineDeadlineBehavior
        Inherits DefaultGanttTimeLineVisualizationBehavior
        Private projectDeadlineField As Date

        Public Property ProjectDeadline As Date
            Get
                Return projectDeadlineField
            End Get
            Set(value As Date)
                If projectDeadlineField <> value Then
                    projectDeadlineField = value
                    OnPropertyChanged(String.Empty)
                End If
            End Set
        End Property

        Protected Overrides Iterator Function GetBackgroundData(state As TimeLineVisualizationState) As IEnumerable
            For Each background In MyBase.GetBackgroundData(state)
                Yield background
            Next

            Dim visibleRange = state.VisibleTimeRange
            Dim deadline = state.Rounder.Round(New DateRange(projectDeadlineField, projectDeadlineField))
            Dim deadlineRange = New Range(Of Long)(deadline.Start.Ticks, deadline.End.Ticks)

            If visibleRange.IntersectsWith(deadlineRange) Then
                Yield New TimeLineDeadlineEventInfo(deadlineRange)
            End If
        End Function
    End Class
    ' << radganttview-howto-customize-the-timeline-block_11-vb

    Public Partial Class HowtoCustomizeTheTimeline
        ' >> radganttview-howto-customize-the-timeline-block_12-vb
        Public Class MyViewModel
            Inherits ViewModelBase
            '...
            Private _ProjectDeadline As Date

            Public Sub New()
                '...
                ProjectDeadline = Date.Now.AddDays(8)
            End Sub

            Public Property ProjectDeadline As Date
                Get
                    Return _ProjectDeadline
                End Get
                Set(value As Date)
                    If _ProjectDeadline <> value Then
                        _ProjectDeadline = value
                        Dim behavior = TryCast(_TimeLineDeadlineBehavior, TimeLineDeadlineBehavior)
                        If behavior IsNot Nothing Then
                            behavior.ProjectDeadline = value
                        End If
                        OnPropertyChanged(Function() ProjectDeadline)
                    End If
                End Set
            End Property

            Public Property _TimeLineDeadlineBehavior As TimeLineDeadlineBehavior
        End Class
        ' << radganttview-howto-customize-the-timeline-block_12-vb
    End Class
End Namespace
