Imports Telerik.Windows.Controls
Imports System.Windows
Imports Telerik.Windows.DragDrop
Imports System.Windows.Input

Namespace WpfApplication.SamplesCS.DragDropManagerCode
    Public Partial Class HowToHowtoSetCursorToArrowWhileDragging
        Inherits Window
        Private SampleListBox As RadListBox
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> dragdropmanager-how-to-howto-set-cursor-to-arrow-while-dragging-block_1-vb
        'Subscribing to the GiveFeedback event
        Public Sub SubscribeToGiveFeedbackEvent()
            Call DragDropManager.AddGiveFeedbackHandler(SampleListBox, New Telerik.Windows.DragDrop.GiveFeedbackEventHandler(AddressOf OnGiveFeedBack))
        End Sub

        'Handling the GiveFeedback event
        Private Sub OnGiveFeedBack(sender As Object, args As Telerik.Windows.DragDrop.GiveFeedbackEventArgs)
            args.SetCursor(Cursors.Arrow)
            args.Handled = True
        End Sub
        ' << dragdropmanager-how-to-howto-set-cursor-to-arrow-while-dragging-block_1-vb
    End Class
End Namespace
