Imports System.Windows
Imports Telerik.Windows.Controls.Scheduling
Imports Telerik.Windows.Controls.GanttView
Imports System

Namespace WpfApplication.SamplesCS.GanttView
    Public Partial Class FeaturesDragAndDropDragdropCustomBehaviors
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub
    End Class

    ' >> radganttview-features-drag-and-drop-dragdrop-custom-behaviors-block_1-vb
    Public Class CustomDragDropBehavior
        Inherits GanttDragDropBehavior
        Protected Overrides Function CanStartDrag(state As SchedulingDragDropState) As Boolean
            Dim task = TryCast(state.DraggedItem, GanttTask)
            If task.IsMilestone Then Return False

            Return MyBase.CanStartDrag(state)
        End Function
    End Class
    ' << radganttview-features-drag-and-drop-dragdrop-custom-behaviors-block_1-vb

    ' >> radganttview-features-drag-and-drop-dragdrop-custom-behaviors-block_3-vb
    Public Class SnappingSchedulingResizeBehavior
        Inherits SchedulingResizeBehavior
        Protected Overrides Sub Resize(state As SchedulingResizeState)
            If state.IsResizeFromEnd Then
                state.DestinationSlot.End = RoundUpDateTime(state.DestinationSlot.End)
            Else
                state.DestinationSlot.Start = RoundUpDateTime(state.DestinationSlot.Start)
            End If

            MyBase.Resize(state)
        End Sub

        Private Function RoundUpDateTime(dateTime As Date) As Date
            Dim result As Date
            If dateTime.Hour >= 12 Then
                result = RoundUpToNextDay(dateTime)
            Else
                result = New DateTime(dateTime.Year, dateTime.Month, dateTime.Day)
            End If

            Return result
        End Function

        Private Shared Function RoundUpToNextDay(dateTime As Date) As Date
            Dim result As Date
            If dateTime.Day = Date.DaysInMonth(dateTime.Year, dateTime.Month) Then
                If dateTime.Month < 12 Then
                    result = New DateTime(dateTime.Year, dateTime.Month + 1, 1)
                Else
                    result = New DateTime(dateTime.Year + 1, 1, 1)
                End If
            Else
                result = New DateTime(dateTime.Year, dateTime.Month, dateTime.Day + 1)
            End If
            Return result
        End Function
    End Class
    ' << radganttview-features-drag-and-drop-dragdrop-custom-behaviors-block_3-vb
End Namespace
