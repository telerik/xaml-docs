Imports System.Linq
Imports System.Windows
Imports Telerik.Windows.Controls.TaskBoard

Namespace WpfApplication.SamplesCS.TaskBoard
    Public Partial Class FeaturesTaskboardcolumndragdropbehavior
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub



        ' >> radtaskboard-features-taskboardcolumndragdropbehavior-block_2-vb
        Public Class CustomDragDropBehavior
            Inherits TaskBoardColumnDragDropBehavior
            Public Overrides Function CanDrop(state As Telerik.Windows.DragDrop.Behaviors.DragDropState) As Boolean
                Dim taskBoardColumnDragDropState = TryCast(state, TaskBoardColumnDragDropState)
                If Equals(taskBoardColumnDragDropState.TargetColumn.Header.ToString(), "Done") Then
                    Return False
                End If

                Return MyBase.CanDrop(state)
            End Function
        End Class
        ' << radtaskboard-features-taskboardcolumndragdropbehavior-block_2-vb
    End Class
    ' >> radtaskboard-features-taskboardcolumndragdropbehavior-block_3-vb
    Public Class CustomDragDropBehavior
        Inherits TaskBoardColumnDragDropBehavior
        Public Overrides Function CanStartDrag(state As Telerik.Windows.DragDrop.Behaviors.DragDropState) As Boolean
            Dim draggedItem = state.DraggedItems.Cast(Of TaskBoardCardModel)().ToList()(0)
            If Equals(draggedItem.State, "Done") Then
                Return False
            End If

            Return MyBase.CanStartDrag(state)
        End Function
    End Class
    ' << radtaskboard-features-taskboardcolumndragdropbehavior-block_3-vb

    Friend Class CustomTask

    End Class
End Namespace
