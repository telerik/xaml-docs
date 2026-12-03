Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Collections.ObjectModel
Imports System.Windows.Controls
Imports Telerik.Windows.Controls.GanttView
Imports Telerik.Windows.Controls.Scheduling
Imports Telerik.Windows.Core
Imports Telerik.Windows.Rendering
Imports Telerik.Windows.Rendering.Virtualization

Namespace WpfApplication.SamplesCS.GanttView
    Public Partial Class HowtoCustomizeTheTimeruler
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Class Scope1
            ' >> radganttview-howto-customize-the-timeruler-block_1-vb
            Public Class MyViewModel
                Inherits ViewModelBase
                Private tasksField As ObservableCollection(Of GanttTask)

                Private visibleTimeField As DateRange

                Public Sub New()
                    Dim [date] = Date.Now
                    Dim ganttAPI = New GanttTask() With {
    .Start = [date],
    .[End] = [date].AddDays(2),
    .Title = "Design public API",
    .Description = "Description: Design public API"
}

                    Dim ganttRendering = New GanttTask() With {
    .Start = [date].AddDays(2).AddHours(8),
    .[End] = [date].AddDays(4),
    .Title = "Gantt Rendering",
    .Description = "Description: Gantt Rendering"
}

                    Dim ganttDemos = New GanttTask() With {
    .Start = [date].AddDays(4.5),
    .[End] = [date].AddDays(7),
    .Title = "Gantt Demos",
    .Description = "Description: Gantt Demos"
}

                    Dim milestone = New GanttTask() With {
    .Start = [date].AddDays(7),
    .[End] = [date].AddDays(7).AddHours(1),
    .Title = "Review",
    .Description = "Review",
    .IsMilestone = True
}


                    ganttRendering.Dependencies.Add(New Dependency With {
                        .FromTask = ganttAPI
                    })
                    ganttDemos.Dependencies.Add(New Dependency With {
                        .FromTask = ganttRendering
                    })

                    Dim iterationTask = New GanttTask() With {
    .Start = [date],
    .[End] = [date].AddDays(7),
    .Title = "Iteration 1"
}

                    tasksField = New ObservableCollection(Of GanttTask)() From {
                        iterationTask
                    }
                    visibleTimeField = New DateRange([date].AddDays(-1), [date].AddDays(9))
                End Sub

                Public Property Tasks As ObservableCollection(Of GanttTask)
                    Get
                        Return tasksField
                    End Get
                    Set(value As ObservableCollection(Of GanttTask))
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
            ' << radganttview-howto-customize-the-timeruler-block_1-vb
        End Class
    End Class

    ' >> radganttview-howto-customize-the-timeruler-block_2-vb
    Public Class TimeRulerDeadlineTickInfo
        Implements IEventInfo, ICellCoordinates
        Private timeRangeField As Range(Of Long)

        Public Sub New(timeRange As Long)
            timeRangeField = New Range(Of Long)(timeRange)
        End Sub

        Public ReadOnly Property TimeRange As Range(Of Long) Implements IEventInfo.TimeRange
            Get
                Return timeRangeField
            End Get
        End Property

        Public ReadOnly Property CellCoordinates As Range(Of Integer) Implements ICellCoordinates.CellCoordinates
            Get
                Return New Range(Of Integer)(0, 2)
            End Get
        End Property
    End Class
    ' << radganttview-howto-customize-the-timeruler-block_2-vb

    Public Partial Class HowtoCustomizeTheTimeruler
        ' >> radganttview-howto-customize-the-timeruler-block_3-vb
        Public Class TimeRulerDeadlineBehavior
            Inherits DefaultTimeRulerVisualizationBehavior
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

            Public Overrides Iterator Function GetVisibleItems(state As TimeRulerVisualizationState) As IEnumerable
                For Each majorTick In MyBase.GetVisibleItems(state)
                    Yield majorTick
                Next

                Yield New TimeRulerDeadlineTickInfo(projectDeadlineField.Ticks)
            End Function
        End Class
        ' << radganttview-howto-customize-the-timeruler-block_3-vb

        ' >> radganttview-howto-customize-the-timeruler-block_4-vb
        Public Class MyViewModel
            Inherits ViewModelBase
            '...
            Private projectDeadlineField As Date = Date.Today

            Private timeRulerDeadlineBehaviorField As TimeRulerDeadlineBehavior

            Public Sub New()
                '...
                timeRulerDeadlineBehaviorField = New TimeRulerDeadlineBehavior()
                ProjectDeadline = Date.Now.AddDays(8)
            End Sub

            '...

            Public Property ProjectDeadline As Date
                Get
                    Return projectDeadlineField
                End Get
                Set(value As Date)
                    If projectDeadlineField <> value Then
                        projectDeadlineField = value
                        Dim behavior = TryCast(timeRulerDeadlineBehaviorField, TimeRulerDeadlineBehavior)
                        If behavior IsNot Nothing Then
                            behavior.ProjectDeadline = value
                        End If
                        OnPropertyChanged(Function() ProjectDeadline)
                    End If
                End Set
            End Property

            Public Property TimeRulerDeadlineBehavior As TimeRulerDeadlineBehavior
                Get
                    Return timeRulerDeadlineBehaviorField
                End Get
                Set(value As TimeRulerDeadlineBehavior)
                    timeRulerDeadlineBehaviorField = value
                    OnPropertyChanged(Function() TimeRulerDeadlineBehavior)
                End Set
            End Property
        End Class
        ' << radganttview-howto-customize-the-timeruler-block_4-vb
    End Class

    ' >> radganttview-howto-customize-the-timeruler-block_5-vb
    Public Class TimeRulerDeadlineContainer
        Inherits Control
        Implements IDataContainer
        Public Sub New()
            DefaultStyleKey = GetType(TimeRulerDeadlineContainer)
        End Sub

        Public Property DataItem As Object Implements IDataContainer.DataItem
    End Class
    ' << radganttview-howto-customize-the-timeruler-block_5-vb

    ' >> radganttview-howto-customize-the-timeruler-block_7-vb
    Public Class TimeRulerDeadlineContainerSelector
        Inherits DefaultTimeRulerContainerSelector
        Private Shared ReadOnly timeRulerDeadlineContainerType As ContainerTypeIdentifier = ContainerTypeIdentifier.FromType(Of TimeRulerDeadlineContainer)()

        Public Overrides Function GetContainerType(item As Object) As ContainerTypeIdentifier
            If TypeOf item Is TimeRulerDeadlineTickInfo Then
                Return timeRulerDeadlineContainerType
            End If
            Return MyBase.GetContainerType(item)
        End Function
    End Class
    ' << radganttview-howto-customize-the-timeruler-block_7-vb
End Namespace
