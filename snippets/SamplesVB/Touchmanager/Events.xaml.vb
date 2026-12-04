Imports System.Windows
Imports Telerik.Windows.Input.Touch

Namespace WpfApplication.SamplesCS.Touchmanager
    Public Partial Class Events
        Inherits Window
        Private uiElement As UIElement = New UIElement()
        ' >> touchmanager-events-block_2-vb
        Public Sub New()
            Me.InitializeComponent()
            Call Telerik.Windows.Input.Touch.TouchManager.AddTapEventHandler(uiElement, New TapEventHandler(AddressOf OnUIElementTap))
            Call Telerik.Windows.Input.Touch.TouchManager.AddTouchDownEventHandler(uiElement, New TouchEventHandler(AddressOf OnUIElementTouchDown))
        End Sub
        Private Sub OnUIElementTap(sender As Object, args As TapEventArgs)
        End Sub

        Private Sub OnUIElementTouchDown(sender As Object, args As TouchEventArgs)
        End Sub
        ' << touchmanager-events-block_2-vb

    End Class
End Namespace
