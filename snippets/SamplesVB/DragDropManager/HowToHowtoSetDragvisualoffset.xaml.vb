Imports System.Windows
Imports System.Windows.Controls
Imports System.Windows.Media
Imports Telerik.Windows.DragDrop

Namespace WpfApplication.SamplesCS.DragDropManagerCode.HowToHowtoSetDragvisualoffsetNs
    Public Partial Class MainWindow
        Inherits Window
        ' >> dragdropmanager-how-to-howto-set-dragvisualoffset-example_2_setting_dragvisualoffset-vb
        Public Sub New()
            Me.InitializeComponent()
            Call DragDropManager.AddDragInitializeHandler(Me.element, New DragInitializeEventHandler(AddressOf OnElementDragInitialize))
        End Sub

        Private Sub OnElementDragInitialize(sender As Object, e As DragInitializeEventArgs)
            e.AllowedEffects = DragDropEffects.All
            e.DragVisual = New TextBlock() With {
                .Text = "Dragging...",
                .Background = Brushes.Bisque
            }

            e.DragVisualOffset = New Point(e.RelativeStartPoint.X - 25, e.RelativeStartPoint.Y - 25)
        End Sub
        ' << dragdropmanager-how-to-howto-set-dragvisualoffset-example_2_setting_dragvisualoffset-vb

    End Class
End Namespace
