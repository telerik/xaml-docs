Imports System.Windows
Imports Telerik.Windows.DragDrop
Imports System.Windows.Controls
Imports System.Windows.Input
Imports DragEventArgs = Telerik.Windows.DragDrop.DragEventArgs

Namespace WpfApplication.SamplesCS.DragDropManagerCode
    Public Partial Class Events
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private myDragPayload As Object = New Object()
    End Class
End Namespace

Namespace WpfApplication.SamplesCS.DragDropManagerCode.EventsBlock1

    Public Partial Class MainWindow
        Inherits Window
        Private source As DependencyObject = New DependencyObject()
        Private frameworkElement As FrameworkElement = New FrameworkElement()

        Private Sub InitializeComponent()
        End Sub

        ' >> dragdropmanager-events-block_1-vb

        Public Sub New()
            InitializeComponent()

            Call DragDropManager.AddDragInitializeHandler(source, New DragInitializeEventHandler(AddressOf OnDragInitialized))
            Call DragDropManager.AddDragDropCompletedHandler(source, New DragDropCompletedEventHandler(AddressOf OnDragDropCompleted))
            Call DragDropManager.AddGiveFeedbackHandler(source, New Telerik.Windows.DragDrop.GiveFeedbackEventHandler(AddressOf OnGiveFeedBack))
            Call DragDropManager.AddQueryContinueDragHandler(source, New Telerik.Windows.DragDrop.QueryContinueDragEventHandler(AddressOf OnQueryContinue))
            Call DragDropManager.AddDragOverHandler(frameworkElement, New Telerik.Windows.DragDrop.DragEventHandler(AddressOf OnElementDragOver))
            Call DragDropManager.AddDragLeaveHandler(frameworkElement, New Telerik.Windows.DragDrop.DragEventHandler(AddressOf OnElementDragLeave))
            Call DragDropManager.AddDropHandler(frameworkElement, New Telerik.Windows.DragDrop.DragEventHandler(AddressOf OnElementDrop))

            ' to unsubscribe from an event, use the remove methods of DragDropManager
            ' e.g.: 
            ' DragDropManager.RemoveDragInitializeHandler(frameworkElement, OnDragInitialized);
            ' DragDropManager.RemoveDragLeaveHandler(frameworkElement, OnElementDragLeave);
        End Sub

        Private Sub OnDragInitialized(sender As Object, e As DragInitializeEventArgs)
        End Sub

        Private Sub OnDragDropCompleted(sender As Object, e As DragDropCompletedEventArgs)
        End Sub

        Private Sub OnGiveFeedBack(sender As Object, args As Telerik.Windows.DragDrop.GiveFeedbackEventArgs)
        End Sub

        Private Sub OnQueryContinue(sender As Object, args As Telerik.Windows.DragDrop.QueryContinueDragEventArgs)
        End Sub

        Private Sub OnElementDragOver(sender As Object, e As DragEventArgs)
        End Sub

        Private Sub OnElementDragLeave(sender As Object, args As DragEventArgs)
        End Sub

        Private Sub OnElementDrop(sender As Object, e As DragEventArgs)
        End Sub
        ' << dragdropmanager-events-block_1-vb
    End Class
End Namespace

Namespace WpfApplication.SamplesCS.DragDropManagerCode
    Public Partial Class Events
        ' >> dragdropmanager-events-block_3-vb
        Private Sub OnDragInitialized(sender As Object, e As DragInitializeEventArgs)
            ' sets the allowed effects of the drag/drop operation
            e.AllowedEffects = DragDropEffects.All

            ' sets the drag visual/cue shown during the drag/drop action
            e.DragVisual = New TextBlock() With {
                .Text = "Dragging..."
            }

            ' sets the dragged data
            e.Data = myDragPayload

            ' sets the offset of the DragVisual from the mouse position
            e.DragVisualOffset = New Point(10, 10)

            ' set e.Cancel if the drag operation shouldn't start
            'e.Cancel = true;
        End Sub
        ' << dragdropmanager-events-block_3-vb

        ' >> dragdropmanager-events-block_4-vb
        Private Sub OnGiveFeedBack(sender As Object, args As Telerik.Windows.DragDrop.GiveFeedbackEventArgs)
            Dim effects As DragDropEffects = args.Effects

            ' set this to false in order to hide the default cursor shown during the drag/drop operation
            args.UseDefaultCursors = False

            ' use this method to set a custom cursor
            args.SetCursor(Cursors.Wait)
        End Sub
        ' << dragdropmanager-events-block_4-vb

        ' >> dragdropmanager-events-block_5-vb
        Private Sub OnQueryContinue(sender As Object, args As Telerik.Windows.DragDrop.QueryContinueDragEventArgs)
            Dim isEscapePressed As Boolean = args.EscapePressed

            ' gets or sets the status of the drag operation
            args.Action = DragAction.Continue

            ' holds information about the state of the modifier keys on the keyboard and the mouse buttons
            Dim keyStates As DragDropKeyStates = args.KeyStates
        End Sub
        ' << dragdropmanager-events-block_5-vb

        ' >> dragdropmanager-events-block_6-vb
        Private Sub OnPreviewGiveFeedBack(sender As Object, args As Telerik.Windows.DragDrop.GiveFeedbackEventArgs)
            Dim effects As DragDropEffects = args.Effects

            ' set this to false in order to hide the default cursor shown during the drag/drop operation
            args.UseDefaultCursors = False

            ' use this method to set a custom cursor
            args.SetCursor(Cursors.Wait)
        End Sub
        ' << dragdropmanager-events-block_6-vb

        ' >> dragdropmanager-events-block_7-vb
        Private Sub OnPreviewQueryContinue(sender As Object, args As Telerik.Windows.DragDrop.QueryContinueDragEventArgs)
            Dim isEscapePressed As Boolean = args.EscapePressed

            ' gets or sets the status of the drag operation
            args.Action = DragAction.Continue

            ' holds information about the state of the modifier keys on the keyboard and the mouse buttons
            Dim keyStates As DragDropKeyStates = args.KeyStates
        End Sub
        ' << dragdropmanager-events-block_7-vb

        ' >> dragdropmanager-events-block_8-vb
        Private Sub OnDragDropCompleted(sender As Object, e As DragDropCompletedEventArgs)
            Dim effects = e.Effects
            Dim draggedData = e.Data
        End Sub
        ' << dragdropmanager-events-block_8-vb

        ' >> dragdropmanager-events-block_9-vb
        Private Sub OnDragOver(sender As Object, e As DragEventArgs)
            ' gets the effects allowed by the originator of the drag/drop operation in DragInitialize
            Dim allowedEffects = e.AllowedEffects

            ' sets the drag/drop effects for the hovered element
            e.Effects = DragDropEffects.All

            ' gets the dragged data object
            Dim draggedData = e.Data
        End Sub
        ' << dragdropmanager-events-block_9-vb

    End Class
End Namespace
