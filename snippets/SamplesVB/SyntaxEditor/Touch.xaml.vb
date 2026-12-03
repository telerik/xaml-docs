Imports Telerik.Windows.Controls
Imports System.Windows
Imports Telerik.Windows.Input.Touch
Imports Telerik.Windows.Controls.SyntaxEditor.UI

Namespace WpfApplication.SamplesCS.SyntaxEditor
    Public Partial Class Touch
        Inherits Window
        Private syntaxEditor As RadSyntaxEditor
        Public Sub New()
            Me.InitializeComponent()
            ' >> radsyntaxeditor-touch-block_2-vb
            syntaxEditor.TouchMarkerDragDistance = 40
            ' << radsyntaxeditor-touch-block_2-vb
        End Sub
    End Class
    Friend Class Wrapper
        Inherits BaseWrapper2

        ' >> radsyntaxeditor-touch-block_1-vb
        Protected Overrides Sub InitializeTouch(presenter As SyntaxEditorPresenter)
            Call Telerik.Windows.Input.Touch.TouchManager.AddSwipeEventHandler(presenter, New SwipeEventHandler(AddressOf OnSwipe))
            MyBase.InitializeTouch(presenter)
        End Sub

        Private Sub OnSwipe(sender As Object, args As SwipeEventArgs)
            ' your custom logic for swiping
            args.Handled = True ' you can omit this if your custom logic does not contradict with the default logic
        End Sub
        ' << radsyntaxeditor-touch-block_1-vb
    End Class
    Friend Class BaseWrapper2
        Protected Overridable Sub InitializeTouch(presenter As SyntaxEditorPresenter)
            Call Telerik.Windows.Input.Touch.TouchManager.AddSwipeEventHandler(presenter, New SwipeEventHandler(AddressOf OnSwipe))
        End Sub
        Private Sub OnSwipe(sender As Object, args As SwipeEventArgs)
            ' default logic for swiping
            args.Handled = True
        End Sub
    End Class
End Namespace
