Imports System.Windows
Imports Telerik.Windows.Input.Touch

Namespace WpfApplication.SamplesCS.Touchmanager
    Public Partial Class GesturesCustomGestures
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> touchmanager-gestures-custom-gestures-block_2-vb
        Public Class MyGestureRecognizer
            Inherits GestureRecognizerBase
            Public Sub New(element As UIElement)
                MyBase.New(element)
            End Sub

            Public Overrides Sub OnTouchEnter(args As GestureRecognizerEventArgs)
            End Sub

            Public Overrides Sub OnTouchDown(args As GestureRecognizerEventArgs)
            End Sub

            Public Overrides Sub OnTouchMove(args As GestureRecognizerEventArgs)
            End Sub

            Public Overrides Sub OnTouchUp(args As GestureRecognizerEventArgs)
            End Sub

            Public Overrides Sub OnTouchLeave(args As GestureRecognizerEventArgs)
            End Sub
        End Class
        ' << touchmanager-gestures-custom-gestures-block_2-vb

        ' >> touchmanager-gestures-custom-gestures-block_4-vb
        Public Class MyGestureRecognizerFactory
            Implements IGestureRecognizerFactory
            Public Function CreateGestureRecognizer(element As UIElement) As GestureRecognizerBase Implements IGestureRecognizerFactory.CreateGestureRecognizer
                Return New MyGestureRecognizer(element)
            End Function

            Public ReadOnly Property Priority As Integer Implements IGestureRecognizerFactory.Priority
                Get
                    Return 0
                End Get
            End Property

            Public Sub RegisterGestureTransitions() Implements IGestureRecognizerFactory.RegisterGestureTransitions
            End Sub
        End Class
        ' << touchmanager-gestures-custom-gestures-block_4-vb

    End Class
End Namespace
