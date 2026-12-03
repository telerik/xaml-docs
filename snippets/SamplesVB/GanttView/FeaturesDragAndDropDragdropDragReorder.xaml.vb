Imports System.Windows
Imports Telerik.Windows.Controls.GanttView
Imports Telerik.Windows.Controls.Scheduling

Namespace WpfApplication.SamplesCS.GanttView
    Public Partial Class FeaturesDragAndDropDragdropDragReorder
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub
    End Class

    Namespace FeaturesDragAndDropDragdropDragReorderNS
        ' >> radganttview-features-drag-and-drop-dragdrop-drag-reorder-block_1-vb
        Public Class CustomGanttTask
            Inherits GanttTask
            Private isDragReorderAllowedField As Boolean

            Public Property IsDragReorderAllowed As Boolean
                Get
                    Return isDragReorderAllowedField
                End Get

                Set(value As Boolean)
                    If isDragReorderAllowedField <> value Then
                        isDragReorderAllowedField = value
                        OnPropertyChanged(Function() IsDragReorderAllowed)
                    End If
                End Set
            End Property
        End Class
        ' << radganttview-features-drag-and-drop-dragdrop-drag-reorder-block_1-vb

        ' >> radganttview-features-drag-and-drop-dragdrop-drag-reorder-block_2-vb
        Public Class CustomGanttDragDropBehavior
            Inherits GanttDragDropBehavior
            Protected Overrides Function CanStartDrag(state As SchedulingDragDropState) As Boolean
                If state.IsReorderOperation Then
                    Return CType(state.DraggedItem, CustomGanttTask).IsDragReorderAllowed
                End If

                Return MyBase.CanStartDrag(state)
            End Function
        End Class
        ' << radganttview-features-drag-and-drop-dragdrop-drag-reorder-block_2-vb
    End Namespace
End Namespace
