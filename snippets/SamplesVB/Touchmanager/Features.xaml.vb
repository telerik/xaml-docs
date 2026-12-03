Imports System.Windows
Imports Telerik.Windows.Input.Touch

Namespace WpfApplication.SamplesCS.Touchmanager
    Public Partial Class Features
        Inherits Window
        Private element As UIElement

        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> touchmanager-features-block_2-vb
        Public Partial Class App
            Inherits Application
            Protected Overrides Sub OnStartup(e As StartupEventArgs)
                Telerik.Windows.Input.Touch.TouchManager.IsEnabled = False
                MyBase.OnStartup(e)
            End Sub
        End Class
        ' << touchmanager-features-block_2-vb

        Private Sub Block4Wrapper()
            ' >> touchmanager-features-block_5-vb
            Telerik.Windows.Input.Touch.TouchManager.SetScrollViewerSwipeMode(element, ScrollViewerSwipeMode.Parent)
            ' << touchmanager-features-block_5-vb
        End Sub

        Private Sub Block7Wrapper()
            ' >> touchmanager-features-block_8-vb
            Telerik.Windows.Input.Touch.TouchManager.SetDragStartTrigger(element, TouchDragStartTrigger.TapHoldAndMove)
            ' << touchmanager-features-block_8-vb
        End Sub

    End Class
End Namespace
